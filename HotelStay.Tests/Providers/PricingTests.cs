using HotelStay.Api.Providers;

namespace HotelStay.Tests.Providers;

public class PricingTests
{
    [Fact]
    public void Nights_ReturnsDayDifference()
    {
        var checkIn = new DateOnly(2026, 9, 10);
        var checkOut = new DateOnly(2026, 9, 13);

        Assert.Equal(3, Pricing.Nights(checkIn, checkOut));
    }

    [Fact]
    public void TotalPrice_IsPerNightRateTimesNights()
    {
        var checkIn = new DateOnly(2026, 9, 10);
        var checkOut = new DateOnly(2026, 9, 13);

        var total = Pricing.TotalPrice(142.50m, checkIn, checkOut);

        Assert.Equal(427.50m, total);
    }

    [Fact]
    public void TotalPrice_OneNightStay_EqualsPerNightRate()
    {
        var checkIn = new DateOnly(2026, 9, 10);
        var checkOut = new DateOnly(2026, 9, 11);

        Assert.Equal(78.00m, Pricing.TotalPrice(78.00m, checkIn, checkOut));
    }
}
