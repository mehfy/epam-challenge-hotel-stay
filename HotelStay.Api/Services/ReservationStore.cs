using System.Collections.Concurrent;
using System.Security.Cryptography;
using HotelStay.Api.Models;

namespace HotelStay.Api.Services;

// In-memory only, resets on API restart — acceptable per "no persistence" scope (spec §5).
public sealed class ReservationStore : IReservationStore
{
    private const string ReferenceChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private readonly ConcurrentDictionary<string, Reservation> _reservations = new();

    public Reservation Add(Func<string, Reservation> createReservation)
    {
        while (true)
        {
            var reference = GenerateReference();
            var reservation = createReservation(reference);

            if (_reservations.TryAdd(reference, reservation))
                return reservation;
        }
    }

    public bool TryGet(string reference, out Reservation reservation) =>
        _reservations.TryGetValue(reference, out reservation!);

    private static string GenerateReference()
    {
        Span<char> suffix = stackalloc char[6];
        for (var i = 0; i < suffix.Length; i++)
            suffix[i] = ReferenceChars[RandomNumberGenerator.GetInt32(ReferenceChars.Length)];

        return $"SKR-{new string(suffix)}";
    }
}
