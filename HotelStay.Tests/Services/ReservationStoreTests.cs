using System.Text.RegularExpressions;
using HotelStay.Api.Models;
using HotelStay.Api.Services;

namespace HotelStay.Tests.Services;

public partial class ReservationStoreTests
{
    private static Reservation BuildReservation(string reference) => new()
    {
        ReferenceNumber = reference,
        GuestName = "Jane Doe",
        DocumentType = DocumentType.Passport,
        DocumentNumber = "P1234567",
        OfferId = "PS-4021",
        ProviderName = "PremierStays",
        Destination = "London",
        CheckIn = new DateOnly(2026, 9, 10),
        CheckOut = new DateOnly(2026, 9, 13),
        RoomType = RoomType.Deluxe,
        TotalPrice = 427.50m,
        CancellationPolicy = new CancellationPolicy(CancellationPolicyType.FreeCancellation, 48),
        CreatedAtUtc = DateTimeOffset.UtcNow
    };

    [Fact]
    public void Add_ThenTryGet_ReturnsSameReservation()
    {
        var store = new ReservationStore();

        var added = store.Add(reference => BuildReservation(reference));

        var found = store.TryGet(added.ReferenceNumber, out var reservation);

        Assert.True(found);
        Assert.Equal(added, reservation);
    }

    [Fact]
    public void TryGet_UnknownReference_ReturnsFalse()
    {
        var store = new ReservationStore();

        var found = store.TryGet("SKR-000000", out _);

        Assert.False(found);
    }

    [GeneratedRegex(@"^SKR-[A-Z0-9]{6}$")]
    private static partial Regex ReferenceFormat();

    [Fact]
    public void Add_GeneratesReferenceMatchingSkrFormat()
    {
        var store = new ReservationStore();

        var added = store.Add(reference => BuildReservation(reference));

        Assert.Matches(ReferenceFormat(), added.ReferenceNumber);
    }

    [Fact]
    public void Add_MultipleReservations_GetDistinctReferences()
    {
        var store = new ReservationStore();

        var first = store.Add(reference => BuildReservation(reference));
        var second = store.Add(reference => BuildReservation(reference));

        Assert.NotEqual(first.ReferenceNumber, second.ReferenceNumber);
    }
}
