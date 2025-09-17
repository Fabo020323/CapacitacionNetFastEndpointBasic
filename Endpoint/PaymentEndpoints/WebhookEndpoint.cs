using FastEndpoints;
using Suntravel.Services.OpenPayService;
using Microsoft.AspNetCore.Http;
using Suntravel.Services.OpenPayService.OpenPayRequest;

namespace Suntravel.Endpoint.PaymentEndpoints
{
    public class WebhookEndpoint(WebhookService webhookService) : EndpointWithoutRequest
    {

        public override void Configure()
        {
            Post("/payments/webhook");
            AllowAnonymous(); // Los webhooks vienen de OpenPay, no de usuarios autenticados
            Summary(s =>
            {
                s.Summary = "Recibir notificaciones de OpenPay";
                s.Description = "Endpoint para recibir webhooks automáticos cuando cambia el estado de un pago";
            });
        }

        public override async Task HandleAsync(CancellationToken ct)
        {
            try
            {
                // Leer el JSON del body
                var jsonContent = await HttpContext.Request.ReadFromJsonAsync<WebhookNotification>(ct);

                if (jsonContent == null)
                {
                    Console.WriteLine("⚠️ Webhook recibido sin contenido válido");
                    HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await HttpContext.Response.WriteAsJsonAsync("Invalid webhook data", cancellationToken: ct);
                    return;
                }

                Console.WriteLine($"📩 Webhook recibido: {jsonContent.Type}");

                // Procesar el webhook
                await webhookService.ProcessWebhookAsync(jsonContent);

                // Responder con 200 para confirmar que recibimos el webhook
                HttpContext.Response.StatusCode = StatusCodes.Status200OK;
                await HttpContext.Response.WriteAsync(string.Empty, ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error procesando webhook: {ex.Message}");
                
                // Aún así respondemos 200 para evitar que OpenPay reintente
                // (pero guardamos el error en logs)
                HttpContext.Response.StatusCode = StatusCodes.Status200OK;
                await HttpContext.Response.WriteAsync(string.Empty, ct);
            }
        }
    }
}
