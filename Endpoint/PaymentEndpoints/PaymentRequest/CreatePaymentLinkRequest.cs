namespace Suntravel.Endpoint.PaymentEndpoints.PaymentRequest
{
       public class CreatePaymentLinkRequest
    {
        public string Description { get; set; } = string.Empty;   // "Transfer to Cancun"
        public decimal Amount { get; set; }                       // 1500.00
        public string CustomerEmail { get; set; } = string.Empty; // "cliente@email.com"
        public string? CustomerName { get; set; }                 // "Juan Perez"
        public string? CustomerPhone { get; set; }                // "+52 55 1234 5678"
        public int RequestId { get; set; }
        
        public string? OpenPayTokenId { get; set; }
        
    }
}