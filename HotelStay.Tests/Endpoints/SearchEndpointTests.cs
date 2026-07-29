using System.Net;
using System.Net.Http.Json;
using HotelStay.Api.Dtos;
using HotelStay.Api.Models;
using HotelStay.Api.Providers;
using HotelStay.Tests.Infrastructure;
using HotelStay.Tests.Services;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HotelStay.Tests.Endpoints;

public class SearchEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Search_MissingRequiredParams_Returns400()
    {
        var response = await _client.GetAsync("/hotels/search?destination=London");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>(TestJson.Options);
        Assert.Equal("ValidationError", error!.Error);
    }

    [Fact]
    public async Task Search_CheckOutBeforeCheckIn_Returns400()
    {
        var response = await _client.GetAsync("/hotels/search?destination=London&checkIn=2026-09-13&checkOut=2026-09-10");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Search_CheckOutEqualsCheckIn_Returns400()
    {
        var response = await _client.GetAsync("/hotels/search?destination=London&checkIn=2026-09-10&checkOut=2026-09-10");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Search_UnrecognizedRoomType_Returns400()
    {
        var response = await _client.GetAsync("/hotels/search?destination=London&checkIn=2026-09-10&checkOut=2026-09-13&roomType=Penthouse");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Search_ValidRequest_Returns200SortedByTotalPriceAscending()
    {
        var response = await _client.GetAsync("/hotels/search?destination=London&checkIn=2026-09-10&checkOut=2026-09-13");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var offers = await response.Content.ReadFromJsonAsync<List<NormalizedRoomOffer>>(TestJson.Options);

        Assert.NotNull(offers);
        Assert.NotEmpty(offers);
        Assert.Equal(offers.OrderBy(o => o.TotalPrice).Select(o => o.OfferId), offers.Select(o => o.OfferId));
        Assert.Contains(offers, o => o.ProviderName == "PremierStays");
        Assert.Contains(offers, o => o.ProviderName == "BudgetNests");
    }

    [Fact]
    public async Task Search_RoomTypeFilter_IsCaseInsensitiveAndFilters()
    {
        var response = await _client.GetAsync("/hotels/search?destination=London&checkIn=2026-09-10&checkOut=2026-09-13&roomType=suite");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var offers = await response.Content.ReadFromJsonAsync<List<NormalizedRoomOffer>>(TestJson.Options);

        Assert.NotNull(offers);
        Assert.NotEmpty(offers);
        Assert.All(offers, o => Assert.Equal(RoomType.Suite, o.RoomType));
    }

    [Fact]
    public async Task Search_NoProvidersReturnOffers_Returns200WithEmptyArray()
    {
        await using var scopedFactory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IHotelProvider>();
                services.AddSingleton<IHotelProvider>(new FakeHotelProvider("Empty", []));
            });
        });
        using var client = scopedFactory.CreateClient();

        var response = await client.GetAsync("/hotels/search?destination=London&checkIn=2026-09-10&checkOut=2026-09-13");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var offers = await response.Content.ReadFromJsonAsync<List<NormalizedRoomOffer>>(TestJson.Options);
        Assert.NotNull(offers);
        Assert.Empty(offers);
    }

    [Fact]
    public async Task Search_OneProviderThrows_StillReturnsHealthyProviderResults()
    {
        await using var scopedFactory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IHotelProvider>();
                services.AddSingleton<IHotelProvider>(new FakeHotelProvider(
                    "Failing", [], throws: new InvalidOperationException("simulated outage")));
                services.AddSingleton<IHotelProvider>(new FakeHotelProvider(
                    "Healthy", [FakeHotelProvider.Offer("h-1", "Healthy", 60m)]));
            });
        });
        using var client = scopedFactory.CreateClient();

        var response = await client.GetAsync("/hotels/search?destination=London&checkIn=2026-09-10&checkOut=2026-09-13");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var offers = await response.Content.ReadFromJsonAsync<List<NormalizedRoomOffer>>(TestJson.Options);
        Assert.NotNull(offers);
        var offer = Assert.Single(offers);
        Assert.Equal("h-1", offer.OfferId);
    }
}
