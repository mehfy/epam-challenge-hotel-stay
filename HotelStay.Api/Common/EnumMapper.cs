namespace HotelStay.Api.Common;

// Enum.TryParse also accepts numeric strings (e.g. "0" -> first enum member),
// which must never count as a recognized value coming from a query string or
// request body — match against member names explicitly instead.
public static class EnumMapper
{
    public static bool TryMapByName<TEnum>(string raw, out TEnum value) where TEnum : struct, Enum
    {
        foreach (var candidate in Enum.GetValues<TEnum>())
        {
            if (string.Equals(candidate.ToString(), raw, StringComparison.OrdinalIgnoreCase))
            {
                value = candidate;
                return true;
            }
        }

        value = default;
        return false;
    }
}
