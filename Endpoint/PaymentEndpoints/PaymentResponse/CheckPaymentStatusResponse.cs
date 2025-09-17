namespace Suntravel.Endpoint.PaymentEndpoints.PaymentResponse
{
    public class CheckPaymentStatusResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;        // pending, completed, failed, cancelled
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public DateTime? PaidAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
    }
}
