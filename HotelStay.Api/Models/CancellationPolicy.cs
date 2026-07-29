namespace HotelStay.Api.Models;

public record CancellationPolicy(
    CancellationPolicyType Type,
    int? CutoffHoursBeforeCheckIn // null when Type == NonRefundable
);
