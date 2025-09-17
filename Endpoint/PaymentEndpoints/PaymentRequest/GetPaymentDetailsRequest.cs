using Suntravel.Abstractions;
using Suntravel.Endpoint.PaymentEndpoints.PaymentResponse;

namespace Suntravel.Endpoint.PaymentEndpoints.PaymentRequest;

public record GetPaymentDetailsRequest(
    string Token,
    decimal Amount,
    int Id) : ICommand<GetPaymentDetailsResponse>;