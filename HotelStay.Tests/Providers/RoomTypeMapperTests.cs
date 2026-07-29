using HotelStay.Api.Models;
using HotelStay.Api.Providers;

namespace HotelStay.Tests.Providers;

public class RoomTypeMapperTests
{
    [Theory]
    [InlineData("Standard", RoomType.Standard)]
    [InlineData("standard", RoomType.Standard)]
    [InlineData("STANDARD", RoomType.Standard)]
    [InlineData("Deluxe", RoomType.Deluxe)]
    [InlineData("deluxe", RoomType.Deluxe)]
    [InlineData("Suite", RoomType.Suite)]
    [InlineData("suite", RoomType.Suite)]
    public void TryMap_RecognizedRoomType_ReturnsTrueAndValue(string raw, RoomType expected)
    {
        var mapped = RoomTypeMapper.TryMap(raw, out var roomType);

        Assert.True(mapped);
        Assert.Equal(expected, roomType);
    }

    [Theory]
    [InlineData("Presidential")]
    [InlineData("family")]
    [InlineData("")]
    [InlineData("2")] // numeric strings must not silently map to an enum value
    public void TryMap_UnrecognizedRoomType_ReturnsFalse(string raw)
    {
        var mapped = RoomTypeMapper.TryMap(raw, out _);

        Assert.False(mapped);
    }
}
