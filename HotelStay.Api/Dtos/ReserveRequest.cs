namespace HotelStay.Api.Dtos;

// Fields are raw strings (not enums/DateOnly) so the handler controls parse
// failures itself and returns the spec's error shape instead of the
// framework's default JSON-binding 400.
public record ReserveRequest(
    string? OfferId,
    string? ProviderName,
    string? Destination,
    string? CheckIn,
    string? CheckOut,
    string? RoomType,
    decimal? TotalPrice,
    ReserveCancellationPolicyDto? CancellationPolicy,
    string? GuestName,
    string? DocumentType,
    string? DocumentNumber
);

public record ReserveCancellationPolicyDto(string? Type, int? CutoffHoursBeforeCheckIn);
