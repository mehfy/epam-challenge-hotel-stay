using System.Net;
using System.Net.Http.Json;
using HotelStay.Api.Dtos;
using HotelStay.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HotelStay.Tests.Endpoints;

public class DestinationsEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetDestinations_Returns200WithDomesticAndInternationalLists()
    {
        var response = await _client.GetAsync("/hotels/destinations");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<DestinationsResponse>(TestJson.Options);

        Assert.NotNull(body);
        Assert.True(body!.Domestic.Count >= 2);
        Assert.True(body.International.Count >= 3);
        Assert.Contains("London", body.International);
        Assert.Contains("Mumbai", body.Domestic);
    }
}
