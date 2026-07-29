using HotelStay.Api.Models;
using HotelStay.Api.Providers;
using HotelStay.Api.Providers.BudgetNests;
using Microsoft.Extensions.Logging.Abstractions;

namespace HotelStay.Tests.Providers;

public class BudgetNestsProviderTests
{
    private static readonly HotelSearchCriteria BaseCriteria = new(
        "London", new DateOnly(2026, 9, 10), new DateOnly(2026, 9, 13), null);

    private static BudgetNestsProvider CreateProvider() =>
        new(NullLogger<BudgetNestsProvider>.Instance);

    [Fact]
    public void ProviderName_IsBudgetNests()
    {
        Assert.Equal("BudgetNests", CreateProvider().ProviderName);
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
        Assert.Contains(offers, o => o.CancellationPolicy.Type == CancellationPolicyType.Flexible);
    }

    [Fact]
    public async Task SearchAsync_FlexibleOffers_HaveFixed24HourCutoff()
    {
        var offers = await CreateProvider().SearchAsync(BaseCriteria);

        Assert.All(
            offers.Where(o => o.CancellationPolicy.Type == CancellationPolicyType.Flexible),
            o => Assert.Equal(24, o.CancellationPolicy.CutoffHoursBeforeCheckIn));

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
    public async Task SearchAsync_UnavailableOffer_IsFilteredOut()
    {
        var offers = await CreateProvider().SearchAsync(BaseCriteria);

        // BN-4422 is seeded with available:false and must never surface.
        Assert.DoesNotContain(offers, o => o.OfferId.Contains("BN-4422"));
    }

    [Fact]
    public async Task SearchAsync_UnrecognizedRoomType_IsDroppedNotThrown()
    {
        var offers = await CreateProvider().SearchAsync(BaseCriteria);

        Assert.DoesNotContain(offers, o => o.OfferId.Contains("BN-5533"));
    }

    [Fact]
    public async Task SearchAsync_RoomTypeFilter_OnlyReturnsMatchingType()
    {
        var criteria = BaseCriteria with { RoomType = RoomType.Deluxe };

        var offers = await CreateProvider().SearchAsync(criteria);

        Assert.NotEmpty(offers);
        Assert.All(offers, o => Assert.Equal(RoomType.Deluxe, o.RoomType));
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

        Assert.All(offers, o => Assert.StartsWith("budgetnests-", o.OfferId));
        Assert.All(offers, o => Assert.Equal("BudgetNests", o.ProviderName));
    }

    [Fact]
    public async Task SearchAsync_MinimalDetailFields_AreNull()
    {
        var offers = await CreateProvider().SearchAsync(BaseCriteria);

        Assert.All(offers, o =>
        {
            Assert.Null(o.Amenities);
            Assert.Null(o.StarRating);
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
