using HotelStay.Api.Models;
using HotelStay.Api.Providers;
using HotelStay.Api.Providers.PremierStays;
using Microsoft.Extensions.Logging.Abstractions;

namespace HotelStay.Tests.Providers;

public class PremierStaysProviderTests
{
    private static readonly HotelSearchCriteria BaseCriteria = new(
        "London", new DateOnly(2026, 9, 10), new DateOnly(2026, 9, 13), null);

    private static PremierStaysProvider CreateProvider() =>
        new(NullLogger<PremierStaysProvider>.Instance);

    [Fact]
    public void ProviderName_IsPremierStays()
    {
        Assert.Equal("PremierStays", CreateProvider().ProviderName);
    }

    [Fact]
    public async Task SearchAsync_CoversEveryRoomType()
    {
        var offers = await CreateProvider().SearchAsync(BaseCriteria);

        Assert.Contains(offers, o => o.RoomType == RoomType.Standard);
        Assert.Contains(offers, o => o.RoomType == RoomType.Deluxe);
        Assert.Contains(offers, o => o.RoomType == RoomType.Suite);
    }

    [Fact]
    public async Task SearchAsync_CoversBothCancellationPolicyFamilies()
    {
        var offers = await CreateProvider().SearchAsync(BaseCriteria);

        Assert.Contains(offers, o => o.CancellationPolicy.Type == CancellationPolicyType.NonRefundable);
        Assert.Contains(offers, o => o.CancellationPolicy.Type == CancellationPolicyType.FreeCancellation);
    }

    [Fact]
    public async Task SearchAsync_FreeCancellationOffers_HaveFixed48HourCutoff()
    {
        var offers = await CreateProvider().SearchAsync(BaseCriteria);

        Assert.All(
            offers.Where(o => o.CancellationPolicy.Type == CancellationPolicyType.FreeCancellation),
            o => Assert.Equal(48, o.CancellationPolicy.CutoffHoursBeforeCheckIn));

        Assert.All(
            offers.Where(o => o.CancellationPolicy.Type == CancellationPolicyType.NonRefundable),
            o => Assert.Null(o.CancellationPolicy.CutoffHoursBeforeCheckIn));
    }

    [Fact]
    public async Task SearchAsync_RatesAreDistinct()
    {
        var offers = await CreateProvider().SearchAsync(BaseCriteria);

        var rates = offers.Select(o => o.PerNightRate).ToList();
        Assert.Equal(rates.Count, rates.Distinct().Count());
    }

    [Fact]
    public async Task SearchAsync_UnrecognizedRoomType_IsDroppedNotThrown()
    {
        var offers = await CreateProvider().SearchAsync(BaseCriteria);

        Assert.DoesNotContain(offers, o => o.OfferId.Contains("PS-9981"));
    }

    [Fact]
    public async Task SearchAsync_RoomTypeFilter_OnlyReturnsMatchingType()
    {
        var criteria = BaseCriteria with { RoomType = RoomType.Suite };

        var offers = await CreateProvider().SearchAsync(criteria);

        Assert.NotEmpty(offers);
        Assert.All(offers, o => Assert.Equal(RoomType.Suite, o.RoomType));
    }

    [Fact]
    public async Task SearchAsync_TotalPrice_IsPerNightRateTimesNights()
    {
        var offers = await CreateProvider().SearchAsync(BaseCriteria);

        Assert.All(offers, o => Assert.Equal(o.PerNightRate * 3, o.TotalPrice));
    }

    [Fact]
    public async Task SearchAsync_OfferId_IsProviderScoped()
    {
        var offers = await CreateProvider().SearchAsync(BaseCriteria);

        Assert.All(offers, o => Assert.StartsWith("premierstays-", o.OfferId));
        Assert.All(offers, o => Assert.Equal("PremierStays", o.ProviderName));
    }

    [Fact]
    public async Task SearchAsync_FullDetailFieldsArePopulated()
    {
        var offers = await CreateProvider().SearchAsync(BaseCriteria);

        Assert.All(offers, o =>
        {
            Assert.NotNull(o.Amenities);
            Assert.NotNull(o.StarRating);
        });
    }

    [Fact]
    public async Task SearchAsync_IsDeterministic_AcrossRepeatedCalls()
    {
        var provider = CreateProvider();

        var first = await provider.SearchAsync(BaseCriteria);
        var second = await provider.SearchAsync(BaseCriteria);

        Assert.Equal(first.Select(o => o.OfferId), second.Select(o => o.OfferId));
    }
}
