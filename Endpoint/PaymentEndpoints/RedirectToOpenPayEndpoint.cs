using System.Globalization;
using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.PaymentEndpoints.PaymentRequest;
using Suntravel.Endpoint.PaymentEndpoints.PaymentResponse;
using Suntravel.Utils;

namespace Suntravel.Endpoint.PaymentEndpoints;

public class RedirectToOpenPayEndpoint : 
    Endpoint<RedirectToOpenPayRequest , Results<Ok<CreatePaymentLinkResponse>, NotFound<string> , ProblemHttpResult , UnauthorizedHttpResult>>
{
    private readonly SuntravelDbContext _ctx;
    private readonly HashService _hashService;

    public RedirectToOpenPayEndpoint(SuntravelDbContext ctx, HashService hashService)
    {
        _ctx = ctx;
        _hashService = hashService;
    }

    public override void Configure()
    {
        Get("/payments/redirect");
        Description(x => x
            .WithName("Redirect To Open Pay")
            .WithSummary("Redirect To OpenPay Web")
            .Produces<CreatePaymentLinkResponse>()
            .ProducesProblem(404)
            .Produces<string>(StatusCodes.Status404NotFound));
    }

    public override async Task HandleAsync(RedirectToOpenPayRequest req, CancellationToken ct)
    {
        var token = req.Token;
        var amountHash = req.AmountHash;
        
        // Buscar el pago en la base de datos
        var payment = await _ctx.Payments
            .Where(p => p.Token == token)
            .SingleOrDefaultAsync(ct);
        
        if(_hashService.VerifyHash(payment!.Amount.ToString(CultureInfo.InvariantCulture),amountHash))
            await HttpContext.Response.WriteAsJsonAsync(
                new CreatePaymentLinkResponse
                { 
                    Success = false, 
                    Message = "Invalid amount"
                }, cancellationToken: ct);
            
        if (payment is null || payment.ExpiresAt < DateTime.UtcNow)
        {
            await HttpContext.Response.WriteAsJsonAsync(
                new CreatePaymentLinkResponse 
                    { 
                        Success = false, 
                        Message = "Invalid Token"
                    }, cancellationToken: ct);
        }

        // Redirigir a OpenPay
        HttpContext.Response.Redirect(payment.PaymentUrl);
    }
}