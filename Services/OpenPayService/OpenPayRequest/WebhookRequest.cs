namespace Suntravel.Services.OpenPayService.OpenPayRequest
{
     // Clases para recibir webhooks de OpenPay
public class WebhookNotification
{
    public string Type { get; set; } = string.Empty;        // "charge.succeeded", "charge.failed", etc.
    public string EventDate { get; set; } = string.Empty;   // Fecha del evento
    public WebhookData Data { get; set; } = new();
}

    public class WebhookData
    {
        public WebhookObject Object { get; set; } = new();
    }

    public class WebhookObject
    {
        public string Id { get; set; } = string.Empty;          // Charge ID
        public string Status { get; set; } = string.Empty;      // completed, failed, cancelled
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
    }
}
