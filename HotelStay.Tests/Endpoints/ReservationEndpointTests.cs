using System.Net;
using System.Net.Http.Json;
using HotelStay.Api.Dtos;
using HotelStay.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HotelStay.Tests.Endpoints;

public class ReservationEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetReservation_UnknownReference_Returns404WithConsistentErrorShape()
    {
        var response = await _client.GetAsync("/hotels/reservation/SKR-ZZZZZZ");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>(TestJson.Options);
        Assert.Equal("NotFound", error!.Error);
        Assert.Contains("SKR-ZZZZZZ", error.Message);
    }
}
