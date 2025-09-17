using FastEndpoints;
using Suntravel.Services.OpenPayService;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.PaymentEndpoints.PaymentResponse;
using Suntravel.Endpoint.PaymentEndpoints.PaymentRequest;
using Suntravel.Services.OpenPayService.OpenPayResponse;
using Suntravel.Services.PaymentService;

namespace Suntravel.Endpoint.PaymentEndpoints
{


    

    public class CreatePaymentLinkEndpoint(OpenPayService openPayService, SuntravelDbContext dbContext, IPaymentService paymentService) : Endpoint<CreatePaymentLinkRequest, CreatePaymentLinkResponse>
    {
       

        public override void Configure()
        {
            Post("/payments/create-link");
            AllowAnonymous(); // Por ahora, luego puedes agregar autenticación
            Summary(s =>
            {
                s.Summary = "Crear link de pago con OpenPay";
                s.Description = "Crea un link de pago para que el cliente pague y recibe notificaciones automáticas por webhook";
            });
        }

        public override async Task HandleAsync(CreatePaymentLinkRequest req, CancellationToken ct)
        {
            try
            {
                var link = await paymentService.HandleCreatePaymentLinkAsync(req,ct);
                
                HttpContext.Response.StatusCode = StatusCodes.Status200OK;
                
                await HttpContext.Response.WriteAsJsonAsync(new CreatePaymentLinkResponse
                {
                    Success = true,
                    Message = "Link de pago creado exitosamente",
                    ChargeId = link.ChargeId,
                    PaymentId = link.PaymentId,
                    ExpiresAt = link.ExpiresAt
                }, cancellationToken: ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error creando payment link: {ex.Message}");
                HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await HttpContext.Response.WriteAsJsonAsync(new CreatePaymentLinkResponse
                {
                    Success = false,
                    Message = $"Error interno: {ex.Message}"
                }, cancellationToken: ct);
            }
        }
    }
}

// // Para cuando se decida asociarla a una solicitud
// if (req.RequestTransferId.HasValue)
// {
//     var requestExists = await _dbContext.RequestTransfers
//         .AnyAsync(rt => rt.Id == req.RequestTransferId.Value, ct);
                    
//     if (!requestExists)
//     {
//         HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
//         await HttpContext.Response.WriteAsJsonAsync(new CreatePaymentLinkResponse
//         {
//             Success = false,
//             Message = "El RequestTransfer especificado no existe"
//         }, cancellationToken: ct);
//         return;
//     }
// }