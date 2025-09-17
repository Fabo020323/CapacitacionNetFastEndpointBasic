namespace Suntravel.Endpoint.PaymentEndpoints.PaymentResponse;

public record GetPaymentDetailsResponse(
    int PaymentId,
    decimal Amount,
    string Description,
    string CustomerEmail,
    string CustomerName,
    string Status,
    DateTime ExpiresAt,
    string ChargeId);