using Microsoft.AspNetCore.Mvc;

namespace Suntravel.Endpoint.PaymentEndpoints.PaymentRequest;

public class RedirectToOpenPayRequest
{
    public string? Token { get; set; }
    public string? AmountHash { get; set; }
}