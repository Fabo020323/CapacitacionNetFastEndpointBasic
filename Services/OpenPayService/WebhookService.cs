using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Models;
using Suntravel.Services.EmailServices;
using Suntravel.Services.EmailServices.DTOs;
using Suntravel.Services.OpenPayService.OpenPayRequest;

namespace Suntravel.Services.OpenPayService
{
    public class WebhookService
    {
        private readonly SuntravelDbContext _dbContext;
        private readonly IEmailService _emailService;

        public WebhookService(SuntravelDbContext dbContext, IEmailService emailService)
        {
            _dbContext = dbContext;
            _emailService = emailService;
        }

        public async Task ProcessWebhookAsync(WebhookNotification notification)
        {
            Console.WriteLine($"📩 Webhook recibido: {notification.Type} para pago {notification.Data.Object.Id}");

            switch (notification.Type)
            {
                case "charge.succeeded":
                    await HandlePaymentSuccess(notification.Data.Object);
                    break;

                case "charge.failed":
                    await HandlePaymentFailure(notification.Data.Object);
                    break;

                case "charge.cancelled":
                    await HandlePaymentCancellation(notification.Data.Object);
                    break;

                default:
                    Console.WriteLine($"⚠️ Tipo de webhook no manejado: {notification.Type}");
                    break;
            }
        }

        private async Task HandlePaymentSuccess(WebhookObject paymentData)
        {
            var payment = await _dbContext.Payments
                .FirstOrDefaultAsync(p => p.ChargeId == paymentData.Id);
            
            

            if (payment != null && payment.Status != "completed")
            {
                var requestDb = await _dbContext.RequestBases
                    .Where(r => payment!.RequestId == r.Id)
                    .SingleOrDefaultAsync();
                
                payment.Status = "completed";
                payment.PaidAt = DateTime.UtcNow;
                requestDb!.Status = RequestStatus.Completed;
                
                await _dbContext.SaveChangesAsync();

                // Enviar email de confirmación automáticamente
                try
                {
                    await _emailService.SendEmailAsync(new EmailRequest
                    {
                        FromName = "Suntravel",
                        FromEmail = "suntravel@gmail.com",
                        ToEmail = payment.CustomerEmail,
                        ToName = payment.CustomerName,
                        Body = $"Hola {payment.CustomerName},\n\n" +
                               $"Tu pago de ${payment.Amount} MXN por '{payment.Description}' ha sido procesado exitosamente.\n\n" +
                               $"ID de transacción: {payment.ChargeId}\n" +
                               $"Fecha: {payment.PaidAt:dd/MM/yyyy HH:mm}\n\n" +
                               $"Gracias por elegir Suntravel.\n\n" +
                               $"Saludos,\nEquipo Suntravel",
                        Subject = "¡Pago confirmado exitosamente!",
                    });
                        
                    // await _emailService.SendEmailAsync(new EmailRequest
                    // {
                    //     FromName = "Suntravel",
                    //      "empresa@tudominio.com", // TODO: Usar valor de configuración
                    //     payment.CustomerName ?? "Cliente",
                    //     payment.CustomerEmail,
                    //     "¡Pago confirmado exitosamente!",
                    //     $"Hola {payment.CustomerName},\n\n" +
                    //     $"Tu pago de ${payment.Amount} MXN por '{payment.Description}' ha sido procesado exitosamente.\n\n" +
                    //     $"ID de transacción: {payment.ChargeId}\n" +
                    //     $"Fecha: {payment.PaidAt:dd/MM/yyyy HH:mm}\n\n" +
                    //     $"Gracias por elegir Suntravel.\n\n" +
                    //     $"Saludos,\nEquipo Suntravel"
                    // });

                    Console.WriteLine($"✅ Pago {payment.ChargeId} completado y email enviado a {payment.CustomerEmail}");
                }
                catch (Exception emailEx)
                {
                    Console.WriteLine($"❌ Error enviando email de confirmación: {emailEx.Message}");
                    // El pago se marcó como completado, solo falló el email
                }
            }
            else if (payment == null)
            {
                Console.WriteLine($"⚠️ Pago {paymentData.Id} no encontrado en la base de datos");
            }
        }

        private async Task HandlePaymentFailure(WebhookObject paymentData)
        {
            var payment = await _dbContext.Payments
                .FirstOrDefaultAsync(p => p.ChargeId == paymentData.Id);

            if (payment != null)
            {
                var requestDb = await _dbContext.RequestBases
                    .Where(r => payment!.RequestId == r.Id)
                    .SingleOrDefaultAsync();
                
                requestDb!.Status = RequestStatus.Failed;
                payment.Status = "failed";
                
                await _dbContext.SaveChangesAsync();

                Console.WriteLine($"❌ Pago {payment.ChargeId} marcado como fallido");

                // Opcional: Enviar email notificando el fallo
                try
                {
                    await _emailService.SendEmailAsync(new EmailRequest
                    {
                        FromName = "Suntravel",
                        FromEmail = "suntravel@gmail.com",
                        ToEmail = payment.CustomerEmail,
                        ToName = payment.CustomerName,
                        Body = $"Hola {payment.CustomerName},\n\n" +
                               $"Lamentamos informarte que el pago de ${payment.Amount} MXN no pudo ser procesado.\n\n" +
                               $"Por favor, intenta nuevamente o contacta con nosotros.\n\n" +
                               $"Saludos,\nEquipo Suntravel",
                        Subject = "Error en el procesamiento del pago"
                    });
                }
                catch (Exception emailEx)
                {
                    Console.WriteLine($"❌ Error enviando email de fallo: {emailEx.Message}");
                }
            }
        }

        private async Task HandlePaymentCancellation(WebhookObject paymentData)
        {
            var payment = await _dbContext.Payments
                .FirstOrDefaultAsync(p => p.ChargeId == paymentData.Id);
            
            var requestDb = await _dbContext.RequestBases
                .Where(r => payment!.RequestId == r.Id)
                .SingleOrDefaultAsync();

            if (payment != null)
            {
                payment.Status = "cancelled";
                requestDb!.Status = RequestStatus.Cancelled;
                await _dbContext.SaveChangesAsync();

                Console.WriteLine($"⚠️ Pago {payment.ChargeId} cancelado por el usuario");
            }
        }
    }
}
