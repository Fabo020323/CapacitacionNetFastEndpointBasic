using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;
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
    [RequirePermission("SendEmailWithAttachmentPermission", "emails", PermissionType.Create, 
                      Description = "Enviar correos con archivos adjuntos")]
    public class SendEmailWithAttachmentEndpoint(
        IEmailService emailService, 
        IOptions<EmailOptions> emailOptions, 
        PermissionChecker permissionChecker) : 
        Endpoint<SendEmailWithAttachmentRequest, Results<Ok<EmailOperationResponse>, BadRequest<EmailOperationResponse>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("/email/send-with-attachment");
            Description(x => x
                .WithName("SendEmailWithAttachment")
                .WithSummary("Envía un correo electrónico con mensaje personalizado y archivo adjunto")
                .Produces<EmailOperationResponse>(StatusCodes.Status200OK)
                .Produces<EmailOperationResponse>(StatusCodes.Status400BadRequest)
                .Produces<UnauthorizedHttpResult>(StatusCodes.Status401Unauthorized));
            AllowFileUploads();
        }

        public override async Task<Results<Ok<EmailOperationResponse>, BadRequest<EmailOperationResponse>, UnauthorizedHttpResult>>
            ExecuteAsync(SendEmailWithAttachmentRequest req, CancellationToken ct)
        {
            // Autorización
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "SendEmailWithAttachmentPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            try
            {
                var options = emailOptions.Value;
                
                // Validar que se proporcione al menos un archivo adjunto
                if (req.Attachment == null)
                {
                    return TypedResults.BadRequest(new EmailOperationResponse
                    {
                        Success = false,
                        Message = "Se requiere al menos un archivo adjunto"
                    });
                }

                // Crear lista de archivos adjuntos
                var attachments = new List<string>();
                
                // Guardar el archivo temporalmente para adjuntarlo, preservando la extensión original
                var originalFileName = req.Attachment.FileName;
                var fileExtension = Path.GetExtension(originalFileName);
                var tempFileName = $"attachment_{Guid.NewGuid()}{fileExtension}";
                var tempFilePath = Path.Combine(Path.GetTempPath(), tempFileName);
                
                using (var stream = new FileStream(tempFilePath, FileMode.Create))
                {
                    await req.Attachment.CopyToAsync(stream, ct);
                }
                attachments.Add(tempFilePath);

                // Usar siempre el email de la empresa como remitente para mejor reputación
                var emailRequest = new Suntravel.Services.EmailServices.DTOs.EmailRequest
                {
                    FromName = "SunTravels - Sistema de Email",
                    FromEmail = options.CompanyEmail,
                    ToName = req.ToName,
                    ToEmail = req.ToEmail,
                    Subject = $"📎 {SanitizeSubject(req.Subject)} - SunTravels",
                    Body = GetEmailText(req.Message),
                    HtmlBody = GetEmailHtml(req.Message),
                    AttachmentFiles = new List<Suntravel.Services.EmailServices.DTOs.EmailAttachment>
                    {
                        new Suntravel.Services.EmailServices.DTOs.EmailAttachment
                        {
                            FilePath = tempFilePath,
                            OriginalFileName = originalFileName,
                            MimeType = GetMimeType(originalFileName)
                        }
                    }
                };

                var success = await emailService.SendEmailAsync(emailRequest);

                // Limpiar archivo temporal
                try
                {
                    if (File.Exists(tempFilePath))
                        File.Delete(tempFilePath);
                }
                catch (Exception ex)
                {
                    // Log pero no fallar por esto
                    Console.WriteLine($"Error al eliminar archivo temporal: {ex.Message}");
                }

                if (success)
                {
                    return TypedResults.Ok(new EmailOperationResponse
                    {
                        Success = true,
                        Message = $"Correo enviado exitosamente a {req.ToEmail} con archivo adjunto"
                    });
                }
                else
                {
                    return TypedResults.BadRequest(new EmailOperationResponse
                    {
                        Success = false,
                        Message = "Error al enviar el correo"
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
                return "Mensaje Importante";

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
        private string GetEmailText(string customMessage)
        {
            return $@"MENSAJE DE SUNTRAVELS

Hola!

{customMessage}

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
        private string GetEmailHtml(string customMessage)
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
        .attachment {{ background-color: #fff3cd; border: 1px solid #ffeaa7; color: #856404; padding: 10px; border-radius: 5px; margin: 15px 0; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <div class=""logo"">🌴 SunTravels</div>
            <h1>Mensaje con Archivo Adjunto</h1>
        </div>
        
        <div class=""content"">
            <div class=""message"">
                <h2>Hola!</h2>
                <p>{customMessage.Replace("\n", "<br>")}</p>
            </div>
            
            <div class=""attachment"">
                <h3>📎 Archivo Adjunto</h3>
                <p>Este mensaje incluye un archivo adjunto para tu revisión.</p>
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

        /// <summary>
        /// Determina el tipo MIME basado en la extensión del archivo
        /// </summary>
        private string GetMimeType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".txt" => "text/plain",
                ".rtf" => "application/rtf",
                ".zip" => "application/zip",
                ".rar" => "application/x-rar-compressed",
                ".7z" => "application/x-7z-compressed",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".tiff" => "image/tiff",
                ".svg" => "image/svg+xml",
                ".mp4" => "video/mp4",
                ".avi" => "video/x-msvideo",
                ".mov" => "video/quicktime",
                ".mp3" => "audio/mpeg",
                ".wav" => "audio/wav",
                ".json" => "application/json",
                ".xml" => "application/xml",
                ".csv" => "text/csv",
                _ => "application/octet-stream" // Tipo genérico para archivos desconocidos
            };
        }
    }
}
