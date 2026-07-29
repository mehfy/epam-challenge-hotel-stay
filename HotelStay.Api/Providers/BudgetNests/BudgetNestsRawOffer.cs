namespace HotelStay.Api.Providers.BudgetNests;

// snake_case, minimal detail, may be unavailable (spec §2.4).
internal record BudgetNestsRawOffer(
    string OfferId,
    string RoomType,
    decimal RatePerNight,
    string Policy,
    bool Available
);
