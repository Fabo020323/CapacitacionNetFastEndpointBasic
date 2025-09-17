using Suntravel.Endpoint.PaymentEndpoints.PaymentRequest;
using Suntravel.Services.OpenPayService.OpenPayResponse;

namespace Suntravel.Services.PaymentService;

public interface IPaymentService
{
    Task<PaymentLinkResult?> HandleCreatePaymentLinkAsync(CreatePaymentLinkRequest request,CancellationToken cancellationToken);
}