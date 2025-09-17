using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Suntravel.Endpoint.EmailEndpoints.EmailResponse;
using Suntravel.Services.EmailServices;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
using Microsoft.Extensions.Options;
using Utils.Options;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace Suntravel.Endpoint.EmailEndpoints
{
    /// <summary>
    /// Endpoint para diagnosticar problemas de email
    /// </summary>
    [RequirePermission("DiagnoseEmailPermission", "email", PermissionType.Other, 
                      Description = "Diagnosticar problemas del servicio de email")]
    public class DiagnoseEmailEndpoint(IEmailService emailService, IOptions<EmailOptions> emailOptions, PermissionChecker permissionChecker) :
        EndpointWithoutRequest<Results<Ok<EmailDiagnosticResponse>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("email/diagnose");
            Summary(s =>
            {
                s.Summary = "Diagnosticar problemas de email";
                s.Description = "Realiza un diagnóstico completo del servicio de email incluyendo conectividad, autenticación y configuración";
                s.Response<Ok<EmailDiagnosticResponse>>(200, "Diagnóstico completado");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<EmailDiagnosticResponse>, UnauthorizedHttpResult>>
            ExecuteAsync(CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "DiagnoseEmailPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            var options = emailOptions.Value;
            var diagnostic = new EmailDiagnosticResponse
            {
                Configuration = new EmailConfigurationDetails
                {
                    SmtpHost = options.SmtpHost ?? "No configurado",
                    SmtpPort = options.SmtpPort,
                    Username = options.Username ?? "No configurado",
                    CompanyEmail = options.CompanyEmail ?? "No configurado",
                    UseSSL = options.UseSsl
                },
                Tests = new List<EmailDiagnosticTest>()
            };

            // Test 1: Validar configuración básica
            var configTest = new EmailDiagnosticTest
            {
                TestName = "Configuración básica",
                Success = !string.IsNullOrEmpty(options.SmtpHost) && 
                         !string.IsNullOrEmpty(options.Username) && 
                         !string.IsNullOrEmpty(options.Password),
                Message = !string.IsNullOrEmpty(options.SmtpHost) && 
                         !string.IsNullOrEmpty(options.Username) && 
                         !string.IsNullOrEmpty(options.Password) 
                         ? "Configuración básica válida" 
                         : "Faltan parámetros de configuración"
            };
            diagnostic.Tests.Add(configTest);

            // Test 2: Conectividad SMTP
            var connectivityTest = new EmailDiagnosticTest
            {
                TestName = "Conectividad SMTP",
                Success = false,
                Message = "Error de conectividad"
            };

            try
            {
                using var client = new SmtpClient();
                // Para IONOS con puerto 465, usar SSL directo; para puerto 587, usar STARTTLS
                var secureSocketOptions = options.SmtpPort == 587 ? SecureSocketOptions.StartTls : 
                                        options.SmtpPort == 465 ? SecureSocketOptions.SslOnConnect :
                                        options.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.None;
                
                await client.ConnectAsync(options.SmtpHost, options.SmtpPort, secureSocketOptions);
                connectivityTest.Success = true;
                connectivityTest.Message = "Conexión SMTP exitosa";
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                connectivityTest.Message = $"Error de conectividad: {ex.Message}";
            }
            diagnostic.Tests.Add(connectivityTest);

            // Test 3: Autenticación
            var authTest = new EmailDiagnosticTest
            {
                TestName = "Autenticación",
                Success = false,
                Message = "Error de autenticación"
            };

            try
            {
                using var client = new SmtpClient();
                // Para IONOS con puerto 465, usar SSL directo; para puerto 587, usar STARTTLS
                var secureSocketOptions = options.SmtpPort == 587 ? SecureSocketOptions.StartTls : 
                                        options.SmtpPort == 465 ? SecureSocketOptions.SslOnConnect :
                                        options.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.None;
                
                await client.ConnectAsync(options.SmtpHost, options.SmtpPort, secureSocketOptions);
                await client.AuthenticateAsync(options.Username, options.Password);
                authTest.Success = true;
                authTest.Message = "Autenticación exitosa";
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                authTest.Message = $"Error de autenticación: {ex.Message}";
            }
            diagnostic.Tests.Add(authTest);

            // Test 4: Validación del servicio
            var serviceTest = new EmailDiagnosticTest
            {
                TestName = "Validación del servicio",
                Success = false,
                Message = "Error en validación del servicio"
            };

            try
            {
                var isValid = await emailService.ValidateConfigurationAsync();
                serviceTest.Success = isValid;
                serviceTest.Message = isValid ? "Servicio validado correctamente" : "Servicio no válido";
            }
            catch (Exception ex)
            {
                serviceTest.Message = $"Error en validación del servicio: {ex.Message}";
            }
            diagnostic.Tests.Add(serviceTest);

            diagnostic.OverallSuccess = diagnostic.Tests.All(t => t.Success);
            diagnostic.Timestamp = DateTime.UtcNow;

            return TypedResults.Ok(diagnostic);
        }
    }

    public class EmailDiagnosticResponse
    {
        public bool OverallSuccess { get; set; }
        public EmailConfigurationDetails Configuration { get; set; } = new();
        public List<EmailDiagnosticTest> Tests { get; set; } = new();
        public DateTime Timestamp { get; set; }
    }

    public class EmailDiagnosticTest
    {
        public string TestName { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
