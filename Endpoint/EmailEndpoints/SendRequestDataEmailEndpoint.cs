using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Suntravel.Data;
using Suntravel.Data.Models;
using Suntravel.Services.EmailServices;
using Suntravel.Services.EmailServices.DTOs;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
using Suntravel.Endpoint.EmailEndpoints.EmailRequest;
using Suntravel.Endpoint.EmailEndpoints.EmailResponse;
using Utils.Options;

namespace Suntravel.Endpoint.EmailEndpoints
{
    [RequirePermission("SendRequestDataEmailPermission", "emails", PermissionType.Create, 
                      Description = "Enviar datos de solicitudes por correo")]
    public class SendRequestDataEmailEndpoint(
        SuntravelDbContext dbContext,
        IEmailService emailService, 
        IOptions<EmailOptions> emailOptions, 
        PermissionChecker permissionChecker) : 
        Endpoint<SendRequestDataEmailRequest, Results<Ok<EmailOperationResponse>, BadRequest<EmailOperationResponse>, NotFound<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("/email/send-request-data");
            Description(x => x
                .WithName("SendRequestDataEmail")
                .WithSummary("Envía los datos de una solicitud a uno o múltiples correos de la empresa")
                .Produces<EmailOperationResponse>(StatusCodes.Status200OK)
                .Produces<EmailOperationResponse>(StatusCodes.Status400BadRequest)
                .Produces<string>(StatusCodes.Status404NotFound)
                .Produces<UnauthorizedHttpResult>(StatusCodes.Status401Unauthorized));
            AllowFileUploads();
        }

        public override async Task<Results<Ok<EmailOperationResponse>, BadRequest<EmailOperationResponse>, NotFound<string>, UnauthorizedHttpResult>>
            ExecuteAsync(SendRequestDataEmailRequest req, CancellationToken ct)
        {
            // Autorización
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "SendRequestDataEmailPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            try
            {
                var options = emailOptions.Value;
                
                // Validar que se proporcione al menos un correo de destino
                if (req.ToEmails == null || !req.ToEmails.Any())
                {
                    return TypedResults.BadRequest(new EmailOperationResponse
                    {
                        Success = false,
                        Message = "Se requiere al menos un correo de destino"
                    });
                }

                // Buscar la solicitud en la base de datos
                var request = await dbContext.RequestBases
                    .FirstOrDefaultAsync(r => r.Id == req.RequestId, ct);

                if (request == null)
                {
                    return TypedResults.NotFound($"Solicitud con ID {req.RequestId} no encontrada");
                }

                // Crear lista de archivos adjuntos si se proporcionan
                var attachments = new List<string>();
                if (req.AdditionalAttachments != null && req.AdditionalAttachments.Any())
                {
                    foreach (var attachment in req.AdditionalAttachments)
                    {
                        var tempFilePath = Path.GetTempFileName();
                        using (var stream = new FileStream(tempFilePath, FileMode.Create))
                        {
                            await attachment.CopyToAsync(stream, ct);
                        }
                        attachments.Add(tempFilePath);
                    }
                }

                // Crear el DTO de datos de solicitud
                var requestEmailData = new RequestEmailData
                {
                    Request = request,
                    ToEmails = req.ToEmails,
                    CustomSubject = req.CustomSubject,
                    CustomMessage = req.CustomMessage,
                    AdditionalAttachments = attachments
                };

                // Usar siempre el email de la empresa como remitente
                var emailRequest = new Suntravel.Services.EmailServices.DTOs.EmailRequest
                {
                    FromName = "SunTravels - Sistema de Solicitudes",
                    FromEmail = options.CompanyEmail,
                    ToName = "Equipo SunTravels",
                    ToEmails = req.ToEmails,
                    Subject = $"📋 {SanitizeSubject(requestEmailData.GetSubject())} - SunTravels",
                    Body = GetEmailText(requestEmailData),
                    HtmlBody = GetEmailHtml(requestEmailData),
                    Attachments = attachments
                };

                var success = await emailService.SendEmailToMultipleRecipientsAsync(emailRequest);

                // Limpiar archivos temporales
                foreach (var tempFile in attachments)
                {
                    try
                    {
                        if (File.Exists(tempFile))
                            File.Delete(tempFile);
                    }
                    catch (Exception ex)
                    {
                        // Log pero no fallar por esto
                        Console.WriteLine($"Error al eliminar archivo temporal: {ex.Message}");
                    }
                }

                if (success)
                {
                    return TypedResults.Ok(new EmailOperationResponse
                    {
                        Success = true,
                        Message = $"Datos de solicitud enviados exitosamente a {req.ToEmails.Count} correo(s)"
                    });
                }
                else
                {
                    return TypedResults.BadRequest(new EmailOperationResponse
                    {
                        Success = false,
                        Message = "Error al enviar los datos de la solicitud"
                    });
                }
            }
            catch (Exception ex)
            {
                return TypedResults.BadRequest(new EmailOperationResponse
                {
                    Success = false,
                    Message = $"Error interno: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Sanitiza el asunto del email para evitar spam
        /// </summary>
        private string SanitizeSubject(string subject)
        {
            if (string.IsNullOrEmpty(subject))
                return "Nueva Solicitud";

            // Remover caracteres sospechosos y limitar longitud
            var sanitized = subject
                .Replace("!!!", "!")
                .Replace("???", "?")
                .Replace("$$$", "$")
                .Replace("URGENTE", "Importante")
                .Replace("GRATIS", "Sin costo")
                .Replace("GANAR", "Obtener")
                .Trim();

            return sanitized.Length > 50 ? sanitized.Substring(0, 47) + "..." : sanitized;
        }

        /// <summary>
        /// Genera el texto del email con formato profesional
        /// </summary>
        private string GetEmailText(RequestEmailData requestEmailData)
        {
            var customMessage = !string.IsNullOrEmpty(requestEmailData.CustomMessage) ? $"{requestEmailData.CustomMessage}\n\n" : "";
            
            return $@"{customMessage}NUEVA SOLICITUD DE VIAJE - SUNTRAVELS

Se ha recibido una nueva solicitud de viaje con los siguientes datos:

INFORMACION DEL CLIENTE:
• Nombre: {requestEmailData.Request.Name} {requestEmailData.Request.LastName}
• Email: {requestEmailData.Request.Email}
• Telefono: {requestEmailData.Request.Phone ?? "No proporcionado"}

DETALLES DEL VIAJE:
• Fecha de viaje: {requestEmailData.Request.DateOfJourney:dd/MM/yyyy}
• Numero de personas: {requestEmailData.Request.NumberOfPeople}
• Estado: {requestEmailData.Request.Status}
• Observaciones: {requestEmailData.Request.Observations ?? "Sin observaciones"}

INFORMACION ADICIONAL:
- Este mensaje fue enviado desde nuestro sistema de email seguro
- Headers anti-spam configurados para mejor entrega
- Autenticacion SPF/DKIM/DMARC implementada

Fecha de solicitud: {DateTime.UtcNow:dd/MM/yyyy HH:mm} UTC

---
Este es un mensaje automatico del sistema SunTravels.";
        }

        /// <summary>
        /// Genera el HTML del email con formato profesional
        /// </summary>
        private string GetEmailHtml(RequestEmailData requestEmailData)
        {
            var customMessage = !string.IsNullOrEmpty(requestEmailData.CustomMessage) ? $"<p>{requestEmailData.CustomMessage}</p>" : "";
            
            return $@"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <title>Nueva Solicitud de Viaje</title>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; margin: 0; padding: 0; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background: linear-gradient(135deg, #2c3e50, #3498db); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }}
        .section {{ background-color: white; padding: 20px; border-radius: 5px; margin: 20px 0; border-left: 4px solid #3498db; }}
        .info {{ background-color: #e8f4fd; border: 1px solid #bee5eb; color: #0c5460; padding: 15px; border-radius: 5px; margin: 20px 0; }}
        .footer {{ text-align: center; color: #666; font-size: 12px; margin-top: 30px; }}
        .logo {{ font-size: 24px; font-weight: bold; margin-bottom: 10px; }}
        .label {{ font-weight: bold; color: #2c3e50; }}
        .status {{ background-color: #d4edda; color: #155724; padding: 5px 10px; border-radius: 3px; font-weight: bold; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <div class=""logo"">🌴 SunTravels</div>
            <h1>Nueva Solicitud de Viaje</h1>
        </div>
        
        <div class=""content"">
            {customMessage}
            
            <div class=""section"">
                <h2>👤 Informacion del Cliente</h2>
                <p><span class=""label"">Nombre:</span> {requestEmailData.Request.Name} {requestEmailData.Request.LastName}</p>
                <p><span class=""label"">Email:</span> {requestEmailData.Request.Email}</p>
                <p><span class=""label"">Telefono:</span> {requestEmailData.Request.Phone ?? "No proporcionado"}</p>
            </div>
            
            <div class=""section"">
                <h2>✈️ Detalles del Viaje</h2>
                <p><span class=""label"">Fecha de viaje:</span> {requestEmailData.Request.DateOfJourney:dd/MM/yyyy}</p>
                <p><span class=""label"">Numero de personas:</span> {requestEmailData.Request.NumberOfPeople}</p>
                <p><span class=""label"">Estado:</span> <span class=""status"">{requestEmailData.Request.Status}</span></p>
                <div class=""info"">
                    <p><span class=""label"">Observaciones:</span></p>
                    <p>{requestEmailData.Request.Observations ?? "Sin observaciones"}</p>
                </div>
            </div>
            
            <div class=""info"">
                <h3>📧 Informacion del Sistema</h3>
                <ul>
                    <li>Este mensaje fue enviado desde nuestro sistema de email seguro</li>
                    <li>Headers anti-spam configurados para mejor entrega</li>
                    <li>Autenticacion SPF/DKIM/DMARC implementada</li>
                </ul>
            </div>
            
            <div class=""section"">
                <p><span class=""label"">Fecha de solicitud:</span> {DateTime.UtcNow:dd/MM/yyyy HH:mm} UTC</p>
            </div>
        </div>
        
        <div class=""footer"">
            <p><strong>El equipo de SunTravels</strong></p>
            <p>---</p>
            <p>Este es un mensaje automatico del sistema de email.</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}
