using HotelStay.Api.Models;

namespace HotelStay.Api.Providers.PremierStays;

public sealed class PremierStaysProvider(ILogger<PremierStaysProvider> logger) : IHotelProvider
{
    public string ProviderName => "PremierStays";

    // Static across all searches for simplicity (§2.5); always available, so no
    // availability filter is needed here. Covers one offer per RoomType, a
    // NonRefundable offer, a FreeCancellation offer, distinct rates, and one
    // unrecognized room type to exercise the drop-and-warn rule (§1.1).
    private static readonly IReadOnlyList<PremierStaysRawOffer> SeedOffers =
    [
        new("PS-4021", "Deluxe", 142.50m, "FreeCancellation", ["WiFi", "Breakfast", "Pool"], 4),
        new("PS-1002", "Standard", 95.00m, "NonRefundable", ["WiFi"], 3),
        new("PS-3050", "Suite", 220.00m, "FreeCancellation", ["WiFi", "Breakfast", "Pool", "Spa"], 5),
        new("PS-9981", "Presidential", 500.00m, "FreeCancellation", ["WiFi", "Butler"], 5)
    ];

    public Task<IReadOnlyList<NormalizedRoomOffer>> SearchAsync(
        HotelSearchCriteria criteria,
        CancellationToken ct = default)
    {
        var results = new List<NormalizedRoomOffer>();

        foreach (var raw in SeedOffers)
        {
            if (!RoomTypeMapper.TryMap(raw.RoomType, out var roomType))
            {
                logger.LogWarning(
                    "PremierStays: dropping offer {OfferId} with unrecognized room type {RoomType}",
                    raw.RoomOfferId, raw.RoomType);
                continue;
            }

            if (criteria.RoomType is not null && criteria.RoomType != roomType)
                continue;

            results.Add(new NormalizedRoomOffer
            {
                OfferId = $"premierstays-{raw.RoomOfferId}",
                ProviderName = ProviderName,
                RoomType = roomType,
                PerNightRate = raw.RatePerNight,
                TotalPrice = Pricing.TotalPrice(raw.RatePerNight, criteria.CheckIn, criteria.CheckOut),
                CancellationPolicy = MapCancellationPolicy(raw.CancellationPolicy),
                Amenities = raw.Amenities,
                StarRating = raw.StarRating
            });
        }

        return Task.FromResult<IReadOnlyList<NormalizedRoomOffer>>(results);
    }

    private static CancellationPolicy MapCancellationPolicy(string raw) =>
        raw == "FreeCancellation"
            ? new CancellationPolicy(CancellationPolicyType.FreeCancellation, 48)
            : new CancellationPolicy(CancellationPolicyType.NonRefundable, null);
}
