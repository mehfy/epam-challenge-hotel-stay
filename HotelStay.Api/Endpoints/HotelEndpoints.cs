using System.Globalization;
using HotelStay.Api.Common;
using HotelStay.Api.Dtos;
using HotelStay.Api.Models;
using HotelStay.Api.Providers;
using HotelStay.Api.Services;

namespace HotelStay.Api.Endpoints;

public static class HotelEndpoints
{
    public static void MapHotelEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/hotels").WithTags("Hotels");

        group.MapGet("/search", Search)
            .WithName("SearchHotels")
            .WithSummary("Search for available hotel room offers across all providers")
            .WithDescription(
                "Fans out to every registered IHotelProvider and returns the combined, " +
                "normalized offers sorted by totalPrice ascending. Returns 200 with an " +
                "empty array when there are no matches — never a 404.")
            .Produces<IReadOnlyList<NormalizedRoomOffer>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .WithOpenApi(operation =>
            {
                operation.Parameters[0].Description = "Destination city, e.g. \"London\".";
                operation.Parameters[1].Description = "Check-in date, ISO 8601 (yyyy-MM-dd).";
                operation.Parameters[2].Description = "Check-out date, ISO 8601 (yyyy-MM-dd). Must be after checkIn.";
                operation.Parameters[3].Description = "Optional room type filter: Standard, Deluxe, or Suite (case-insensitive).";
                return operation;
            });

        group.MapPost("/reserve", Reserve)
            .WithName("ReserveHotel")
            .WithSummary("Create a reservation from a previously searched offer")
            .WithDescription(
                "The client echoes back the offer snapshot it received from /hotels/search " +
                "(no server-side offer persistence between calls). Rejects with 422 when the " +
                "destination is international and documentType is NationalId.")
            .Accepts<ReserveRequest>("application/json")
            .Produces<Reservation>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        group.MapGet("/reservation/{reference}", GetReservation)
            .WithName("GetReservation")
            .WithSummary("Look up a previously created reservation by its reference number")
            .Produces<Reservation>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .WithOpenApi(operation =>
            {
                operation.Parameters[0].Description = "Reservation reference number, e.g. \"SKR-7F3A9C\".";
                return operation;
            });

        group.MapGet("/destinations", GetDestinations)
            .WithName("GetDestinations")
            .WithSummary("List the server's known destinations and their domestic/international classification")
            .WithDescription(
                "Single source of truth for the domestic/international rule enforced by " +
                "/hotels/reserve — the frontend should consume this live rather than hardcoding a copy.")
            .Produces<DestinationsResponse>(StatusCodes.Status200OK);
    }

    private static async Task<IResult> Search(
        string? destination,
        string? checkIn,
        string? checkOut,
        string? roomType,
        IHotelSearchService searchService,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(destination) || string.IsNullOrWhiteSpace(checkIn) || string.IsNullOrWhiteSpace(checkOut))
            return ApiResults.ValidationError("destination, checkIn, and checkOut are required");

        if (!TryParseDate(checkIn, out var checkInDate))
            return ApiResults.ValidationError("checkIn must be a valid ISO 8601 date");

        if (!TryParseDate(checkOut, out var checkOutDate))
            return ApiResults.ValidationError("checkOut must be a valid ISO 8601 date");

        if (checkOutDate <= checkInDate)
            return ApiResults.ValidationError("checkOut must be after checkIn");

        RoomType? roomTypeFilter = null;
        if (!string.IsNullOrWhiteSpace(roomType))
        {
            if (!RoomTypeMapper.TryMap(roomType, out var parsed))
                return ApiResults.ValidationError("roomType must be one of: Standard, Deluxe, Suite");
            roomTypeFilter = parsed;
        }

        var criteria = new HotelSearchCriteria(destination, checkInDate, checkOutDate, roomTypeFilter);
        var offers = await searchService.SearchAsync(criteria, ct);
        return Results.Ok(offers);
    }

    private static IResult Reserve(ReserveRequest request, IReservationStore store)
    {
        if (string.IsNullOrWhiteSpace(request.OfferId))
            return ApiResults.ValidationError("offerId is required");
        if (string.IsNullOrWhiteSpace(request.ProviderName))
            return ApiResults.ValidationError("providerName is required");
        if (string.IsNullOrWhiteSpace(request.Destination))
            return ApiResults.ValidationError("destination is required");
        if (string.IsNullOrWhiteSpace(request.CheckIn))
            return ApiResults.ValidationError("checkIn is required");
        if (string.IsNullOrWhiteSpace(request.CheckOut))
            return ApiResults.ValidationError("checkOut is required");
        if (string.IsNullOrWhiteSpace(request.RoomType))
            return ApiResults.ValidationError("roomType is required");
        if (request.TotalPrice is null)
            return ApiResults.ValidationError("totalPrice is required");
        if (request.CancellationPolicy is null || string.IsNullOrWhiteSpace(request.CancellationPolicy.Type))
            return ApiResults.ValidationError("cancellationPolicy.type is required");
        if (string.IsNullOrWhiteSpace(request.GuestName))
            return ApiResults.ValidationError("guestName is required");
        if (string.IsNullOrWhiteSpace(request.DocumentType))
            return ApiResults.ValidationError("documentType is required");
        if (string.IsNullOrWhiteSpace(request.DocumentNumber))
            return ApiResults.ValidationError("documentNumber is required");

        if (!TryParseDate(request.CheckIn, out var checkIn))
            return ApiResults.ValidationError("checkIn must be a valid ISO 8601 date");
        if (!TryParseDate(request.CheckOut, out var checkOut))
            return ApiResults.ValidationError("checkOut must be a valid ISO 8601 date");
        if (!RoomTypeMapper.TryMap(request.RoomType, out var roomType))
            return ApiResults.ValidationError("roomType must be one of: Standard, Deluxe, Suite");
        if (!EnumMapper.TryMapByName<DocumentType>(request.DocumentType, out var documentType))
            return ApiResults.ValidationError("documentType must be one of: Passport, NationalId");
        if (!EnumMapper.TryMapByName<CancellationPolicyType>(request.CancellationPolicy.Type, out var policyType))
            return ApiResults.ValidationError("cancellationPolicy.type must be one of: FreeCancellation, Flexible, NonRefundable");

        if (Destinations.IsInternational(request.Destination) && documentType == DocumentType.NationalId)
            return ApiResults.UnprocessableEntity($"Passport is required for international destination: {request.Destination}");

        var cancellationPolicy = new CancellationPolicy(policyType, request.CancellationPolicy.CutoffHoursBeforeCheckIn);

        var reservation = store.Add(reference => new Reservation
        {
            ReferenceNumber = reference,
            GuestName = request.GuestName,
            DocumentType = documentType,
            DocumentNumber = request.DocumentNumber,
            OfferId = request.OfferId,
            ProviderName = request.ProviderName,
            Destination = request.Destination,
            CheckIn = checkIn,
            CheckOut = checkOut,
            RoomType = roomType,
            TotalPrice = request.TotalPrice.Value,
            CancellationPolicy = cancellationPolicy,
            CreatedAtUtc = DateTimeOffset.UtcNow
        });

        return Results.Created($"/hotels/reservation/{reservation.ReferenceNumber}", reservation);
    }

    private static IResult GetReservation(string reference, IReservationStore store) =>
        store.TryGet(reference, out var reservation)
            ? Results.Ok(reservation)
            : ApiResults.NotFound($"Reservation not found: {reference}");

    private static IResult GetDestinations() =>
        Results.Ok(new DestinationsResponse(Destinations.Domestic, Destinations.International));

    private static bool TryParseDate(string raw, out DateOnly date) =>
        DateOnly.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
}
