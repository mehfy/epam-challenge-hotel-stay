using System.Net;
using System.Net.Http.Json;
using HotelStay.Api.Dtos;
using HotelStay.Api.Models;
using HotelStay.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HotelStay.Tests.Endpoints;

public class ReserveEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static object ValidReserveBody(
        string destination = "London",
        string documentType = "Passport",
        string documentNumber = "P1234567") => new
        {
            offerId = "PS-4021",
            providerName = "PremierStays",
            destination,
            checkIn = "2026-09-10",
            checkOut = "2026-09-13",
            roomType = "Deluxe",
            totalPrice = 427.50m,
            cancellationPolicy = new { type = "FreeCancellation", cutoffHoursBeforeCheckIn = 48 },
            guestName = "Jane Doe",
            documentType,
            documentNumber
        };

    [Fact]
    public async Task Reserve_MissingRequiredField_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/hotels/reserve", new { providerName = "PremierStays" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>(TestJson.Options);
        Assert.Equal("ValidationError", error!.Error);
    }

    [Fact]
    public async Task Reserve_InvalidCheckInDate_Returns400()
    {
        var body = new
        {
            offerId = "PS-4021",
            providerName = "PremierStays",
            destination = "London",
            checkIn = "not-a-date",
            checkOut = "2026-09-13",
            roomType = "Deluxe",
            totalPrice = 427.50m,
            cancellationPolicy = new { type = "FreeCancellation", cutoffHoursBeforeCheckIn = 48 },
            guestName = "Jane Doe",
            documentType = "Passport",
            documentNumber = "P1234567"
        };

        var response = await _client.PostAsJsonAsync("/hotels/reserve", body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Reserve_InternationalDestinationWithNationalId_Returns422()
    {
        var body = ValidReserveBody(destination: "London", documentType: "NationalId", documentNumber: "N1234567");

        var response = await _client.PostAsJsonAsync("/hotels/reserve", body);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>(TestJson.Options);
        Assert.Equal("UnprocessableEntity", error!.Error);
        Assert.Contains("London", error.Message);
        Assert.Contains("Passport", error.Message);
    }

    [Fact]
    public async Task Reserve_DomesticDestinationWithNationalId_Succeeds()
    {
        var body = ValidReserveBody(destination: "Mumbai", documentType: "NationalId", documentNumber: "N1234567");

        var response = await _client.PostAsJsonAsync("/hotels/reserve", body);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Reserve_InternationalDestinationWithPassport_Succeeds()
    {
        var body = ValidReserveBody(destination: "Tokyo", documentType: "Passport", documentNumber: "P9998887");

        var response = await _client.PostAsJsonAsync("/hotels/reserve", body);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Reserve_DomesticDestinationWithPassport_Succeeds()
    {
        var body = ValidReserveBody(destination: "Jaipur", documentType: "Passport", documentNumber: "P9998887");

        var response = await _client.PostAsJsonAsync("/hotels/reserve", body);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Reserve_ValidRequest_Returns201WithGeneratedReferenceNumberAndSnapshot()
    {
        var response = await _client.PostAsJsonAsync("/hotels/reserve", ValidReserveBody());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var reservation = await response.Content.ReadFromJsonAsync<Reservation>(TestJson.Options);

        Assert.NotNull(reservation);
        Assert.StartsWith("SKR-", reservation!.ReferenceNumber);
        Assert.Equal("Jane Doe", reservation.GuestName);
        Assert.Equal(427.50m, reservation.TotalPrice);
        Assert.Equal(RoomType.Deluxe, reservation.RoomType);
        Assert.Equal(CancellationPolicyType.FreeCancellation, reservation.CancellationPolicy.Type);
    }

    [Fact]
    public async Task Reserve_ThenFetch_ReturnsSameReservation()
    {
        var createResponse = await _client.PostAsJsonAsync("/hotels/reserve", ValidReserveBody());
        var created = await createResponse.Content.ReadFromJsonAsync<Reservation>(TestJson.Options);

        var fetchResponse = await _client.GetAsync($"/hotels/reservation/{created!.ReferenceNumber}");

        Assert.Equal(HttpStatusCode.OK, fetchResponse.StatusCode);
        var fetched = await fetchResponse.Content.ReadFromJsonAsync<Reservation>(TestJson.Options);
        Assert.Equal(created.ReferenceNumber, fetched!.ReferenceNumber);
        Assert.Equal(created.TotalPrice, fetched.TotalPrice);
    }
}
