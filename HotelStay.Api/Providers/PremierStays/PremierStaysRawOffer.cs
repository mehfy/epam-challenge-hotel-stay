namespace HotelStay.Api.Providers.PremierStays;

// PascalCase, full detail, always available (spec §2.3).
internal record PremierStaysRawOffer(
    string RoomOfferId,
    string RoomType,
    decimal RatePerNight,
    string CancellationPolicy,
    IReadOnlyList<string> Amenities,
    int StarRating
);
