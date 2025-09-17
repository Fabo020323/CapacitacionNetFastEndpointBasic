namespace Suntravel.Endpoint.PaymentEndpoints.PaymentRequest
{
    public class CheckPaymentStatusRequest
    {
        public string ChargeId { get; set; } = string.Empty;  // ID del charge de OpenPay
    }
}