using Microsoft.EntityFrameworkCore;
using Suntravel.Abstractions;
using Suntravel.Data;
using Suntravel.Endpoint.PaymentEndpoints.PaymentRequest;
using Suntravel.Endpoint.PaymentEndpoints.PaymentResponse;
using Suntravel.Utils;

namespace Suntravel.Endpoint.PaymentEndpoints.Handlers;

public class GetPaymentDetailsHandler : IRequestHandler<GetPaymentDetailsRequest,GetPaymentDetailsResponse>
{
    private readonly SuntravelDbContext _ctx;

    public GetPaymentDetailsHandler(SuntravelDbContext ctx)
    {
        _ctx = ctx;
    }

    // public async Task<Result<GetPaymentDetailsResponse>> HandleAsync(GetPaymentDetailsRequest request,
    //     CancellationToken cancellationToken = default)
    // {
    //     var payment = await _ctx.Payments
    //         .Where(p => p.Token == request.Token && 
    //                     p.Amount == request.Amount && 
    //                     request.Id == p.RequestId)
    //         .SingleOrDefaultAsync(cancellationToken);
    //
    //     return payment == null
    //         ? null
    //         : new GetPaymentDetailsResponse(payment.Id,
    //             payment.Amount,
    //             payment.Description,
    //             payment.CustomerEmail,
    //             payment.CustomerName,
    //             payment.Status,
    //             payment.ExpiresAt,
    //             payment.ChargeId);
    // }
    public Task<Result<GetPaymentDetailsResponse>> HandleAsync(GetPaymentDetailsRequest request, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}