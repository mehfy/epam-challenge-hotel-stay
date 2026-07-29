using HotelStay.Api.Models;

namespace HotelStay.Api.Providers;

public interface IHotelProvider
{
    string ProviderName { get; }

    Task<IReadOnlyList<NormalizedRoomOffer>> SearchAsync(
        HotelSearchCriteria criteria,
        CancellationToken ct = default);
}
