using FastEndpoints;
using Suntravel.Services.OpenPayService;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.PaymentEndpoints.PaymentRequest;
using Suntravel.Endpoint.PaymentEndpoints.PaymentResponse;

namespace Suntravel.Endpoint.PaymentEndpoints
{
    public class CheckPaymentStatusEndpoint(OpenPayService openPayService, SuntravelDbContext dbContext)
     : Endpoint<CheckPaymentStatusRequest, CheckPaymentStatusResponse>
    {
        

        public override void Configure()
        {
            Get("/payments/status/{chargeId}");
            AllowAnonymous();
            Summary(s =>
            {
                s.Summary = "Consultar estado de un pago";
                s.Description = "Verifica el estado actual de un pago tanto en OpenPay como en la base de datos local";
            });
        }

        public override async Task HandleAsync(CheckPaymentStatusRequest req, CancellationToken ct)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(req.ChargeId))
                {
                    HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await HttpContext.Response.WriteAsJsonAsync(new CheckPaymentStatusResponse
                    {
                        Success = false,
                        Message = "ChargeId es requerido"
                    }, cancellationToken: ct);
                    return;
                }

                // Buscar en nuestra base de datos primero
                var localPayment = await dbContext.Payments
                    .FirstOrDefaultAsync(p => p.ChargeId == req.ChargeId, ct);

                if (localPayment == null)
                {
                    HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                    await HttpContext.Response.WriteAsJsonAsync(new CheckPaymentStatusResponse
                    {
                        Success = false,
                        Message = "Pago no encontrado"
                    }, cancellationToken: ct);
                    return;
                }

                // Verificar con OpenPay para asegurar que tenemos el estado más actualizado
                try
                {
                    var openPayStatus = await openPayService.VerifyPaymentAsync(req.ChargeId);
                    
                    // Actualizar nuestro estado local si es diferente
                    if (localPayment.Status != openPayStatus.Status)
                    {
                        Console.WriteLine($"🔄 Actualizando estado local de {localPayment.Status} a {openPayStatus.Status}");
                        localPayment.Status = openPayStatus.Status;
                        
                        if (openPayStatus.Status == "completed" && localPayment.PaidAt == null)
                        {
                            localPayment.PaidAt = DateTime.UtcNow;
                        }
                        
                        await dbContext.SaveChangesAsync(ct);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ No se pudo verificar con OpenPay: {ex.Message}");
                    // Continuamos con el estado local
                }

                HttpContext.Response.StatusCode = StatusCodes.Status200OK;
                await HttpContext.Response.WriteAsJsonAsync(new CheckPaymentStatusResponse
                {
                    Success = true,
                    Message = "Estado de pago obtenido",
                    Status = localPayment.Status,
                    Amount = localPayment.Amount,
                    Description = localPayment.Description,
                    CustomerEmail = localPayment.CustomerEmail,
                    PaidAt = localPayment.PaidAt,
                    ExpiresAt = localPayment.ExpiresAt
                }, cancellationToken: ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error consultando estado de pago: {ex.Message}");
                HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await HttpContext.Response.WriteAsJsonAsync(new CheckPaymentStatusResponse
                {
                    Success = false,
                    Message = $"Error interno: {ex.Message}"
                }, cancellationToken: ct);
            }
        }
    }
}
