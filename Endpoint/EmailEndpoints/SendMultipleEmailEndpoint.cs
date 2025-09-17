using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Suntravel.Endpoint.EmailEndpoints.EmailRequest;
using Suntravel.Endpoint.EmailEndpoints.EmailResponse;
using Suntravel.Services.EmailServices;
using Suntravel.Services.EmailServices.DTOs;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
using Microsoft.Extensions.Options;
using Utils.Options;

namespace Suntravel.Endpoint.EmailEndpoints
{
    /// <summary>
    /// Endpoint para envío de email a múltiples destinatarios
    /// </summary>
    [RequirePermission("SendMultipleEmailPermission", "email", PermissionType.Other, 
                      Description = "Enviar correos electrónicos a múltiples destinatarios")]
    public class SendMultipleEmailEndpoint(IEmailService emailService, PermissionChecker permissionChecker, IOptions<EmailOptions> emailOptions) :
        Endpoint<SendMultipleEmailRequest, Results<Ok<EmailOperationResponse>, BadRequest<EmailOperationResponse>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("email/send-multiple");
            Summary(s =>
            {
                s.Summary = "Enviar correo electrónico a múltiples destinatarios";
                s.Description = "Envía un correo electrónico a una lista de destinatarios";
                s.Response<Ok<EmailOperationResponse>>(200, "El correo fue enviado exitosamente a todos los destinatarios");
                s.Response<BadRequest<EmailOperationResponse>>(400, "Error en los datos de entrada o envío fallido");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<EmailOperationResponse>, BadRequest<EmailOperationResponse>, UnauthorizedHttpResult>>
            ExecuteAsync(SendMultipleEmailRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "SendMultipleEmailPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            try
            {
                var options = emailOptions.Value;
                
                // Usar siempre el email de la empresa como remitente para mejor reputación
                var emailRequest = new Suntravel.Services.EmailServices.DTOs.EmailRequest
                {
                    FromName = "SunTravels - Sistema de Email",
                    FromEmail = options.CompanyEmail, // Usar email de la empresa
                    ToName = req.ToName,
                    ToEmails = req.ToEmails,
                    Subject = $"📧 {SanitizeSubject(req.Subject)} - SunTravels",
                    Body = GetEmailText(req.Body),
                    HtmlBody = GetEmailHtml(req.Body),
                    Attachments = req.Attachments
                };

                var success = await emailService.SendEmailToMultipleRecipientsAsync(emailRequest);

                if (success)
                {
                    return TypedResults.Ok(new EmailOperationResponse
                    {
                        Success = true,
                        Message = $"Correo enviado exitosamente a {req.ToEmails.Count} destinatarios",
                        Details = $"Asunto: {req.Subject}, Destinatarios: {string.Join(", ", req.ToEmails)}"
                    });
                }
                else
                {
                    return TypedResults.BadRequest(new EmailOperationResponse
                    {
                        Success = false,
                        Message = "Error al enviar el correo electrónico a los destinatarios",
                        Details = "Verifique la configuración del servicio de email"
                    });
                }
            }
            catch (Exception ex)
            {
                return TypedResults.BadRequest(new EmailOperationResponse
                {
                    Success = false,
                    Message = "Error interno al procesar la solicitud",
                    Details = ex.Message
                });
            }
        }

        /// <summary>
        /// Sanitiza el asunto del email para evitar que sea marcado como spam
        /// </summary>
        private string SanitizeSubject(string subject)
        {
            if (string.IsNullOrEmpty(subject))
                return "Mensaje de SunTravels";

            // Remover caracteres que pueden ser considerados spam
            var sanitized = subject
                .Replace("!!!", "!")
                .Replace("???", "?")
                .Replace("$$$", "$")
                .Replace("URGENTE", "Importante")
                .Replace("URGENT", "Important")
                .Replace("GRATIS", "Sin costo")
                .Replace("FREE", "No cost")
                .Replace("GANE", "Obtenga")
                .Replace("WIN", "Get")
                .Replace("OFERTA", "Promoción")
                .Replace("OFFER", "Promotion")
                .Replace("DESCUENTO", "Ahorro")
                .Replace("DISCOUNT", "Save")
                .Replace("CLICK AQUI", "Ver más")
                .Replace("CLICK HERE", "See more");

            // Limitar la longitud del asunto
            if (sanitized.Length > 100)
            {
                sanitized = sanitized.Substring(0, 97) + "...";
            }

            return sanitized;
        }

        /// <summary>
        /// Genera el texto del email con formato profesional
        /// </summary>
        private string GetEmailText(string customBody)
        {
            return $@"MENSAJE DE SUNTRAVELS

Hola!

{customBody}

INFORMACION ADICIONAL:
- Este mensaje fue enviado desde nuestro sistema de email seguro
- Headers anti-spam configurados para mejor entrega
- Autenticacion SPF/DKIM/DMARC implementada

Si tienes alguna pregunta, no dudes en contactarnos.

El equipo de SunTravels
---
Este es un mensaje automatico del sistema de email.";
        }

        /// <summary>
        /// Genera el HTML del email con formato profesional
        /// </summary>
        private string GetEmailHtml(string customBody)
        {
            return $@"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <title>Mensaje de SunTravels</title>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; margin: 0; padding: 0; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #2c3e50, #3498db); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }}
        .message {{ background-color: white; padding: 20px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #3498db; }}
        .info {{ background-color: #e8f4fd; border: 1px solid #bee5eb; color: #0c5460; padding: 15px; border-radius: 5px; margin: 20px 0; }}
        .footer {{ text-align: center; color: #666; font-size: 12px; margin-top: 30px; }}
        .logo {{ font-size: 24px; font-weight: bold; margin-bottom: 10px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <div class=""logo"">🌴 SunTravels</div>
            <h1>Mensaje Importante</h1>
        </div>
        
        <div class=""content"">
            <div class=""message"">
                <h2>Hola!</h2>
                <p>{customBody.Replace("\n", "<br>")}</p>
            </div>
            
            <div class=""info"">
                <h3>📧 Informacion del Sistema</h3>
                <ul>
                    <li>Este mensaje fue enviado desde nuestro sistema de email seguro</li>
                    <li>Headers anti-spam configurados para mejor entrega</li>
                    <li>Autenticacion SPF/DKIM/DMARC implementada</li>
                </ul>
            </div>
            
            <p>Si tienes alguna pregunta, no dudes en contactarnos.</p>
            
            <div class=""footer"">
                <p><strong>El equipo de SunTravels</strong></p>
                <p>---</p>
                <p>Este es un mensaje automatico del sistema de email.</p>
            </div>
        </div>
    </div>
</body>
</html>";
        }
    }
}
