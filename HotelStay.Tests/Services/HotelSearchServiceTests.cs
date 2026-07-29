using HotelStay.Api.Providers;
using HotelStay.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace HotelStay.Tests.Services;

public class HotelSearchServiceTests
{
    private static readonly HotelSearchCriteria Criteria = new(
        "London", new DateOnly(2026, 9, 10), new DateOnly(2026, 9, 13), null);

    [Fact]
    public async Task SearchAsync_AggregatesOffersFromAllProviders()
    {
        var providerA = new FakeHotelProvider("A", [FakeHotelProvider.Offer("a-1", "A", 100m)]);
        var providerB = new FakeHotelProvider("B", [FakeHotelProvider.Offer("b-1", "B", 50m)]);
        var service = new HotelSearchService([providerA, providerB], NullLogger<HotelSearchService>.Instance);

        var results = await service.SearchAsync(Criteria);

        Assert.Equal(2, results.Count);
        Assert.Contains(results, o => o.OfferId == "a-1");
        Assert.Contains(results, o => o.OfferId == "b-1");
    }

    [Fact]
    public async Task SearchAsync_SortsByTotalPriceAscending()
    {
        var provider = new FakeHotelProvider("A",
        [
            FakeHotelProvider.Offer("expensive", "A", 500m),
            FakeHotelProvider.Offer("cheap", "A", 50m),
            FakeHotelProvider.Offer("mid", "A", 200m)
        ]);
        var service = new HotelSearchService([provider], NullLogger<HotelSearchService>.Instance);

        var results = await service.SearchAsync(Criteria);

        Assert.Equal(["cheap", "mid", "expensive"], results.Select(o => o.OfferId));
    }

    [Fact]
    public async Task SearchAsync_OneProviderThrows_OthersStillReturnResults()
    {
        var failing = new FakeHotelProvider("Failing", [], throws: new InvalidOperationException("simulated outage"));
        var healthy = new FakeHotelProvider("Healthy", [FakeHotelProvider.Offer("h-1", "Healthy", 75m)]);
        var service = new HotelSearchService([failing, healthy], NullLogger<HotelSearchService>.Instance);

        var results = await service.SearchAsync(Criteria);

        var offer = Assert.Single(results);
        Assert.Equal("h-1", offer.OfferId);
    }

    [Fact]
    public async Task SearchAsync_NoProvidersReturnResults_ReturnsEmptyList()
    {
        var providerA = new FakeHotelProvider("A", []);
        var service = new HotelSearchService([providerA], NullLogger<HotelSearchService>.Instance);

        var results = await service.SearchAsync(Criteria);

        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchAsync_CallsEveryRegisteredProvider()
    {
        var providerA = new FakeHotelProvider("A", []);
        var providerB = new FakeHotelProvider("B", []);
        var service = new HotelSearchService([providerA, providerB], NullLogger<HotelSearchService>.Instance);

        await service.SearchAsync(Criteria);

        Assert.Equal(1, providerA.CallCount);
        Assert.Equal(1, providerB.CallCount);
    }
}
