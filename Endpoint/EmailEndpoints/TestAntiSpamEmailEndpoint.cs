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
    /// Endpoint para probar el envío de emails con headers anti-spam
    /// </summary>
    [RequirePermission("TestAntiSpamEmailPermission", "email", PermissionType.Other, 
                      Description = "Probar envío de emails con headers anti-spam")]
    public class TestAntiSpamEmailEndpoint(IEmailService emailService, IOptions<EmailOptions> emailOptions, PermissionChecker permissionChecker) :
        Endpoint<TestAntiSpamEmailRequest, Results<Ok<EmailOperationResponse>, BadRequest<EmailOperationResponse>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("email/test-anti-spam");
            Summary(s =>
            {
                s.Summary = "Probar email con headers anti-spam";
                s.Description = "Envía un email de prueba con headers anti-spam configurados para verificar que llegue al inbox";
                s.Response<Ok<EmailOperationResponse>>(200, "Email de prueba enviado exitosamente");
                s.Response<BadRequest<EmailOperationResponse>>(400, "Error en el envío del email de prueba");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<EmailOperationResponse>, BadRequest<EmailOperationResponse>, UnauthorizedHttpResult>>
            ExecuteAsync(TestAntiSpamEmailRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "TestAntiSpamEmailPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            try
            {
                var options = emailOptions.Value;
                
                // Crear email de prueba con headers anti-spam
                var emailRequest = new Suntravel.Services.EmailServices.DTOs.EmailRequest
                {
                    FromName = "SunTravels - Sistema de Pruebas",
                    FromEmail = options.CompanyEmail,
                    ToName = req.ToName,
                    ToEmail = req.ToEmail,
                    Subject = "🧪 Prueba de Email Anti-Spam - SunTravels",
                    Body = GetTestEmailText(),
                    HtmlBody = GetTestEmailHtml(),
                    Attachments = new List<string>()
                };

                var success = await emailService.SendEmailAsync(emailRequest);

                if (success)
                {
                    return TypedResults.Ok(new EmailOperationResponse
                    {
                        Success = true,
                        Message = $"Email de prueba enviado exitosamente a {req.ToEmail}",
                        Details = "Verifica tu bandeja de entrada (y carpeta de spam si no aparece). Este email incluye headers anti-spam optimizados."
                    });
                }
                else
                {
                    return TypedResults.BadRequest(new EmailOperationResponse
                    {
                        Success = false,
                        Message = "Error al enviar el email de prueba",
                        Details = "Verifica la configuración del servicio de email"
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

        private string GetTestEmailText()
        {
            return @"PRUEBA DE EMAIL ANTI-SPAM - SunTravels

Hola!

Este es un email de prueba para verificar que nuestros emails lleguen correctamente a tu bandeja de entrada y no sean marcados como spam.

CARACTERISTICAS DE ESTE EMAIL:
- Headers anti-spam configurados
- Autenticacion SPF/DKIM/DMARC
- Identificacion del remitente
- Contenido optimizado para filtros

Si recibes este email en tu bandeja de entrada, excelente! Nuestro sistema anti-spam esta funcionando correctamente.

Si este email llega a tu carpeta de spam, por favor:
1. Marcalo como No es spam
2. Agrega support@suntravelsonline.com a tus contactos
3. Revisa la configuracion de tu cliente de email

Gracias por ayudarnos a mejorar nuestro servicio!

El equipo de SunTravels
---
Este es un mensaje automatico del sistema de pruebas.";
        }

        private string GetTestEmailHtml()
        {
            return @"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <title>Prueba Anti-Spam - SunTravels</title>
    <style>
        body { font-family: Arial, sans-serif; line-height: 1.6; color: #333; margin: 0; padding: 0; }
        .container { max-width: 600px; margin: 0 auto; padding: 20px; }
        .header { background: linear-gradient(135deg, #2c3e50, #3498db); color: white; padding: 30px; text-align: center; border-radius: 10px 10px 0 0; }
        .content { background-color: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; }
        .success { background-color: #d4edda; border: 1px solid #c3e6cb; color: #155724; padding: 15px; border-radius: 5px; margin: 20px 0; }
        .warning { background-color: #fff3cd; border: 1px solid #ffeaa7; color: #856404; padding: 15px; border-radius: 5px; margin: 20px 0; }
        .footer { background-color: #34495e; color: white; padding: 20px; text-align: center; font-size: 12px; border-radius: 0 0 10px 10px; }
        .emoji { font-size: 24px; }
        .checklist { list-style: none; padding: 0; }
        .checklist li { padding: 5px 0; }
        .checklist li:before { content: '✓ '; }
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1><span class=""emoji"">🧪</span> Prueba Anti-Spam</h1>
            <p>SunTravels - Sistema de Pruebas</p>
        </div>
        <div class=""content"">
            <h2>Hola!</h2>
            <p>Este es un email de prueba para verificar que nuestros emails lleguen correctamente a tu bandeja de entrada y no sean marcados como spam.</p>
            
            <div class=""success"">
                <h3>Caracteristicas de este email:</h3>
                <ul class=""checklist"">
                    <li>Headers anti-spam configurados</li>
                    <li>Autenticacion SPF/DKIM/DMARC</li>
                    <li>Identificacion del remitente</li>
                    <li>Contenido optimizado para filtros</li>
                </ul>
            </div>
            
            <div class=""success"">
                <h3>Excelente!</h3>
                <p>Si recibes este email en tu <strong>bandeja de entrada</strong>, nuestro sistema anti-spam esta funcionando correctamente.</p>
            </div>
            
            <div class=""warning"">
                <h3>Si este email llega a spam:</h3>
                <ol>
                    <li>Marcalo como <strong>No es spam</strong></li>
                    <li>Agrega <strong>support@suntravelsonline.com</strong> a tus contactos</li>
                    <li>Revisa la configuracion de tu cliente de email</li>
                </ol>
            </div>
            
            <p>Gracias por ayudarnos a mejorar nuestro servicio!</p>
            <p><strong>El equipo de SunTravels</strong></p>
        </div>
        <div class=""footer"">
            <p>Este es un mensaje automatico del sistema de pruebas.</p>
            <p>© 2025 SunTravels. Todos los derechos reservados.</p>
        </div>
    </div>
</body>
</html>";
        }
    }

    public class TestAntiSpamEmailRequest
    {
        public string ToName { get; set; } = string.Empty;
        public string ToEmail { get; set; } = string.Empty;
    }
}
