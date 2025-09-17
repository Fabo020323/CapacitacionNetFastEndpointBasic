namespace Suntravel.Data.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public string ChargeId { get; set; } = string.Empty;           // ID del Charge en OpenPay
        public string Description { get; set; } = string.Empty;        // Descripción del pago
        public decimal Amount { get; set; }                            // Monto en MXN
        public string Currency { get; set; } = "MXN";                  // Moneda
        public string Status { get; set; } = "pending";                // pending, completed, failed, cancelled
        public string CustomerEmail { get; set; } = string.Empty;      // Email del cliente
        public string? CustomerName { get; set; }                      // Nombre del cliente
        public string? CustomerPhone { get; set; }                     // Teléfono del cliente
        public string PaymentMethod { get; set; } = "payment_link";    // payment_link, card, oxxo, etc.
        public string? PaymentUrl { get; set; }                        // URL del payment link
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;     // Cuándo se creó
        public DateTime? PaidAt { get; set; }                          // Cuándo se pagó
        public DateTime ExpiresAt { get; set; }                        // Cuándo expira
        public string Token { get; set; } = string.Empty;
        public int RequestId { get; set; }
        
        // // Campos opcionales para asociar con la Request, revisar más tarde
        // public int? RequestTransferId { get; set; }                    // Asociar con RequestTransfer si aplica
        // public RequestTransfer? RequestTransfer { get; set; }          // Navegación opcional
        
        // Metadata adicional (JSON string para datos extra)

    }
}
