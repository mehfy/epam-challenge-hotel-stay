namespace HotelStay.Api.Models;

public record Reservation
{
    public required string ReferenceNumber { get; init; }  // e.g. "SKR-7F3A9C"
    public required string GuestName { get; init; }
    public required DocumentType DocumentType { get; init; }
    public required string DocumentNumber { get; init; }
    public required string OfferId { get; init; }
    public required string ProviderName { get; init; }
    public required string Destination { get; init; }
    public required DateOnly CheckIn { get; init; }
    public required DateOnly CheckOut { get; init; }
    public required RoomType RoomType { get; init; }
    public required decimal TotalPrice { get; init; }
    public required CancellationPolicy CancellationPolicy { get; init; }
    public required DateTimeOffset CreatedAtUtc { get; init; }
}
