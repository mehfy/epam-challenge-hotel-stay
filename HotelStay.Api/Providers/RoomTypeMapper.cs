using HotelStay.Api.Common;
using HotelStay.Api.Models;

namespace HotelStay.Api.Providers;

// Unrecognized provider room-type strings must be dropped, not thrown (§1.1) —
// shared so both providers apply the same case-insensitive mapping rule.
internal static class RoomTypeMapper
{
    public static bool TryMap(string raw, out RoomType roomType) =>
        EnumMapper.TryMapByName(raw, out roomType);
}
