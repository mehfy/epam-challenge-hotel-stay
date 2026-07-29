using HotelStay.Api.Common;
using HotelStay.Api.Models;

namespace HotelStay.Tests.Common;

public class EnumMapperTests
{
    [Theory]
    [InlineData("Passport", DocumentType.Passport)]
    [InlineData("passport", DocumentType.Passport)]
    [InlineData("NationalId", DocumentType.NationalId)]
    [InlineData("nationalid", DocumentType.NationalId)]
    public void TryMapByName_RecognizedName_ReturnsTrueAndValue(string raw, DocumentType expected)
    {
        var mapped = EnumMapper.TryMapByName<DocumentType>(raw, out var value);

        Assert.True(mapped);
        Assert.Equal(expected, value);
    }

    [Theory]
    [InlineData("0")] // numeric strings must not silently map to the first enum member
    [InlineData("1")]
    [InlineData("Visa")]
    [InlineData("")]
    public void TryMapByName_UnrecognizedName_ReturnsFalse(string raw)
    {
        var mapped = EnumMapper.TryMapByName<DocumentType>(raw, out _);

        Assert.False(mapped);
    }
}
