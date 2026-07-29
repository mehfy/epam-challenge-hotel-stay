using HotelStay.Api.Models;

namespace HotelStay.Api.Providers;

public record HotelSearchCriteria(
    string Destination,
    DateOnly CheckIn,
    DateOnly CheckOut,
    RoomType? RoomType // null = no filter
);
