namespace HotelStay.Api.Models;

public record NormalizedRoomOffer
{
    public required string OfferId { get; init; }         // provider-scoped id, e.g. "premierstays-PS-4021"
    public required string ProviderName { get; init; }    // "PremierStays" | "BudgetNests"
    public required RoomType RoomType { get; init; }
    public required decimal PerNightRate { get; init; }
    public required decimal TotalPrice { get; init; }      // PerNightRate * nights, computed at aggregation time
    public required CancellationPolicy CancellationPolicy { get; init; }

    // Optional / provider-dependent — null when provider doesn't supply it (BudgetNests)
    public IReadOnlyList<string>? Amenities { get; init; }
    public int? StarRating { get; init; }
}
