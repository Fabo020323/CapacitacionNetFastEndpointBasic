namespace Suntravel.Services.OpenPayService.OpenPayResponse
{
    public class PaymentLinkResult
    {
        public string ChargeId { get; set; } = string.Empty;
        public string PaymentUrl { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public int PaymentId { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; } 
    }
}
