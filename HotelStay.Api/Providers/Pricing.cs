namespace HotelStay.Api.Providers;

// Shared helper so every provider computes TotalPrice identically (§2.1).
internal static class Pricing
{
    public static int Nights(DateOnly checkIn, DateOnly checkOut) =>
        checkOut.DayNumber - checkIn.DayNumber;

    public static decimal TotalPrice(decimal perNightRate, DateOnly checkIn, DateOnly checkOut) =>
        perNightRate * Nights(checkIn, checkOut);
}
