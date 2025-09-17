using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Suntravel.Endpoint.EmailEndpoints.EmailResponse;
using Suntravel.Services.EmailServices;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
using Microsoft.Extensions.Options;
using Utils.Options;

namespace Suntravel.Endpoint.EmailEndpoints
{
    /// <summary>
    /// Endpoint para validar la configuración del servicio de email
    /// </summary>
    [RequirePermission("ValidateEmailPermission", "email", PermissionType.Other, 
                      Description = "Validar configuración del servicio de email")]
    public class ValidateEmailConfigurationEndpoint(IEmailService emailService, IOptions<EmailOptions> emailOptions, PermissionChecker permissionChecker) :
        EndpointWithoutRequest<Results<Ok<EmailValidationResponse>, BadRequest<EmailValidationResponse>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("email/validate-configuration");
            Summary(s =>
            {
                s.Summary = "Validar configuración de email";
                s.Description = "Valida la configuración actual del servicio de email y prueba la conectividad";
                s.Response<Ok<EmailValidationResponse>>(200, "La configuración es válida");
                s.Response<BadRequest<EmailValidationResponse>>(400, "Error en la configuración o validación fallida");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<EmailValidationResponse>, BadRequest<EmailValidationResponse>, UnauthorizedHttpResult>>
            ExecuteAsync(CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "ValidateEmailPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            try
            {
                var isValid = await emailService.ValidateConfigurationAsync();
                var options = emailOptions.Value;

                var response = new EmailValidationResponse
                {
                    IsValid = isValid,
                    Message = isValid 
                        ? "La configuración de email es válida y la conectividad funciona correctamente"
                        : "Error en la configuración de email o problemas de conectividad",
                    Configuration = new EmailConfigurationDetails
                    {
                        SmtpHost = options.SmtpHost,
                        SmtpPort = options.SmtpPort,
                        Username = options.Username,
                        CompanyEmail = options.CompanyEmail,
                        UseSSL = true // Asumiendo que siempre usa SSL
                    }
                };

                if (isValid)
                {
                    return TypedResults.Ok(response);
                }
                else
                {
                    return TypedResults.BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return TypedResults.BadRequest(new EmailValidationResponse
                {
                    IsValid = false,
                    Message = "Error interno al validar la configuración",
                    Configuration = new EmailConfigurationDetails()
                });
            }
        }
    }
}
