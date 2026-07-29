namespace HotelStay.Api.Models;

public enum CancellationPolicyType
{
    FreeCancellation,   // PremierStays: up to 48h before check-in
    Flexible,           // BudgetNests: up to 24h before check-in
    NonRefundable        // both providers
}
