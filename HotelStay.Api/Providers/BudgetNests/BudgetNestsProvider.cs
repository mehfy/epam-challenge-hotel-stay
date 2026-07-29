using HotelStay.Api.Models;

namespace HotelStay.Api.Providers.BudgetNests;

public sealed class BudgetNestsProvider(ILogger<BudgetNestsProvider> logger) : IHotelProvider
{
    public string ProviderName => "BudgetNests";

    // Static across all searches for simplicity (§2.5). Covers one offer per
    // RoomType, a NonRefundable offer, a Flexible offer, distinct rates, an
    // available:false offer to prove filtering, and one unrecognized room
    // type to exercise the drop-and-warn rule (§1.1).
    private static readonly IReadOnlyList<BudgetNestsRawOffer> SeedOffers =
    [
        new("BN-1187", "standard", 78.00m, "flexible", true),
        new("BN-2200", "deluxe", 110.00m, "strict", true),
        new("BN-3311", "suite", 199.00m, "flexible", true),
        new("BN-4422", "standard", 65.00m, "nonrefundable", false),
        new("BN-5533", "family", 88.00m, "flexible", true)
    ];

    public Task<IReadOnlyList<NormalizedRoomOffer>> SearchAsync(
        HotelSearchCriteria criteria,
        CancellationToken ct = default)
    {
        var results = new List<NormalizedRoomOffer>();

        foreach (var raw in SeedOffers)
        {
            if (!raw.Available)
                continue;

            if (!RoomTypeMapper.TryMap(raw.RoomType, out var roomType))
            {
                logger.LogWarning(
                    "BudgetNests: dropping offer {OfferId} with unrecognized room type {RoomType}",
                    raw.OfferId, raw.RoomType);
                continue;
            }

            if (criteria.RoomType is not null && criteria.RoomType != roomType)
                continue;

            results.Add(new NormalizedRoomOffer
            {
                OfferId = $"budgetnests-{raw.OfferId}",
                ProviderName = ProviderName,
                RoomType = roomType,
                PerNightRate = raw.RatePerNight,
                TotalPrice = Pricing.TotalPrice(raw.RatePerNight, criteria.CheckIn, criteria.CheckOut),
                CancellationPolicy = MapCancellationPolicy(raw.Policy),
                Amenities = null,
                StarRating = null
            });
        }

        return Task.FromResult<IReadOnlyList<NormalizedRoomOffer>>(results);
    }

    private static CancellationPolicy MapCancellationPolicy(string raw) =>
        string.Equals(raw, "flexible", StringComparison.OrdinalIgnoreCase)
            ? new CancellationPolicy(CancellationPolicyType.Flexible, 24)
            : new CancellationPolicy(CancellationPolicyType.NonRefundable, null);
}
