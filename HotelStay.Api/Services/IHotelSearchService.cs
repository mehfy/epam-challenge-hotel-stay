using HotelStay.Api.Models;
using HotelStay.Api.Providers;

namespace HotelStay.Api.Services;

public interface IHotelSearchService
{
    Task<IReadOnlyList<NormalizedRoomOffer>> SearchAsync(HotelSearchCriteria criteria, CancellationToken ct = default);
}
