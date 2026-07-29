namespace HotelStay.Api.Dtos;

public record DestinationsResponse(IReadOnlyList<string> Domestic, IReadOnlyList<string> International);
