namespace HotelStay.Api.Dtos;

// Consistent error shape for all endpoints (spec §3).
public record ErrorResponse(string Error, string Message, object? Details);
