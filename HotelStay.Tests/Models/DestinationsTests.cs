using HotelStay.Api.Models;

namespace HotelStay.Tests.Models;

public class DestinationsTests
{
    [Fact]
    public void HasAtLeastTwoDomesticAndThreeInternational()
    {
        Assert.True(Destinations.Domestic.Count >= 2);
        Assert.True(Destinations.International.Count >= 3);
    }

    [Theory]
    [InlineData("London")]
    [InlineData("london")]
    [InlineData("New York")]
    public void IsInternational_KnownInternationalDestination_ReturnsTrue(string destination)
    {
        Assert.True(Destinations.IsInternational(destination));
        Assert.False(Destinations.IsDomestic(destination));
    }

    [Theory]
    [InlineData("Mumbai")]
    [InlineData("mumbai")]
    [InlineData("Jaipur")]
    public void IsDomestic_KnownDomesticDestination_ReturnsTrue(string destination)
    {
        Assert.True(Destinations.IsDomestic(destination));
        Assert.False(Destinations.IsInternational(destination));
    }

    [Fact]
    public void UnknownDestination_IsNeitherDomesticNorInternational()
    {
        Assert.False(Destinations.IsKnown("Atlantis"));
        Assert.False(Destinations.IsInternational("Atlantis"));
        Assert.False(Destinations.IsDomestic("Atlantis"));
    }
}
