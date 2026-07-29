using HotelStay.Api.Models;
using HotelStay.Api.Providers;

namespace HotelStay.Tests.Services;

internal sealed class FakeHotelProvider(
    string providerName,
    IReadOnlyList<NormalizedRoomOffer> offers,
    Exception? throws = null) : IHotelProvider
{
    public string ProviderName => providerName;
    public int CallCount { get; private set; }

    public Task<IReadOnlyList<NormalizedRoomOffer>> SearchAsync(HotelSearchCriteria criteria, CancellationToken ct = default)
    {
        CallCount++;

        if (throws is not null)
            throw throws;

        return Task.FromResult(offers);
    }

    public static NormalizedRoomOffer Offer(string offerId, string providerName, decimal totalPrice) => new()
    {
        OfferId = offerId,
        ProviderName = providerName,
        RoomType = RoomType.Standard,
        PerNightRate = totalPrice,
        TotalPrice = totalPrice,
        CancellationPolicy = new CancellationPolicy(CancellationPolicyType.NonRefundable, null)
    };
}
