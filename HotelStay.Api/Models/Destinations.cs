namespace HotelStay.Api.Models;

// Static, server-owned lookup — single source of truth for domestic/international
// classification, referenced by server-side validation and exposed to the
// frontend via GET /hotels/destinations so client and server never drift.
public static class Destinations
{
    public static readonly IReadOnlyList<string> Domestic =
    [
        "Mumbai",
        "Jaipur"
    ];

    public static readonly IReadOnlyList<string> International =
    [
        "London",
        "New York",
        "Tokyo",
        "Paris",
        "Dubai"
    ];

    public static bool IsInternational(string destination) =>
        International.Contains(destination, StringComparer.OrdinalIgnoreCase);

    public static bool IsDomestic(string destination) =>
        Domestic.Contains(destination, StringComparer.OrdinalIgnoreCase);

    public static bool IsKnown(string destination) =>
        IsInternational(destination) || IsDomestic(destination);
}
