namespace Suntravel.Endpoint.PaymentEndpoints.PaymentResponse
{
    public class CreatePaymentLinkResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;              // URL para que pague el cliente
        public string? ChargeId { get; set; }                     // ID del charge en OpenPay
        public int? PaymentId { get; set; }                       // ID interno en nuestra DB
        public DateTime? ExpiresAt { get; set; }                  // Cuándo expira el link
    }
}
