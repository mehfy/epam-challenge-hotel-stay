using HotelStay.Api.Models;
using HotelStay.Api.Providers;

namespace HotelStay.Api.Services;

// Fans out to all registered providers with Task.WhenAll and catches
// per-provider exceptions so one failing/outaged provider doesn't fail the
// whole search (spec §2.1 resilience assumption).
public sealed class HotelSearchService(IEnumerable<IHotelProvider> providers, ILogger<HotelSearchService> logger)
    : IHotelSearchService
{
    public async Task<IReadOnlyList<NormalizedRoomOffer>> SearchAsync(
        HotelSearchCriteria criteria,
        CancellationToken ct = default)
    {
        var tasks = providers.Select(provider => SearchProviderAsync(provider, criteria, ct));
        var resultsByProvider = await Task.WhenAll(tasks);

        return [.. resultsByProvider.SelectMany(offers => offers).OrderBy(offer => offer.TotalPrice)];
    }

    private async Task<IReadOnlyList<NormalizedRoomOffer>> SearchProviderAsync(
        IHotelProvider provider,
        HotelSearchCriteria criteria,
        CancellationToken ct)
    {
        try
        {
            return await provider.SearchAsync(criteria, ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Provider {ProviderName} failed during search; excluding from results", provider.ProviderName);
            return [];
        }
    }
}
