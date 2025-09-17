using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.UserEndpoints.UsersEndpoint.UsersRequest;
using Suntravel.Endpoint.UserEndpoints.UsersEndpoint.UsersResponse;
using Suntravel.Services.UserProfile;
using Suntravel.Services.EmailServices;
using Suntravel.Services.EmailServices.DTOs;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.UserEndpoints.UsersEndpoint
{
    [RequirePermission("UpdateUserProfilePermission", "users", PermissionType.Edit,
                      Description = "Actualizar perfil del usuario actual")]
    public class UpdateProfileLandingEndpoint(SuntravelDbContext dbContext,
                                       UserProfileService profileService,
                                       IEmailService emailService,
                                       PermissionChecker permissionChecker) :
        Endpoint<UpdateProfileRequest, Results<Ok<UpdateProfileResponse>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("/users/profile_landing");
            Summary(s =>
            {
                s.Summary = "Actualizar perfil del usuario";
                s.Description = "Permite actualizar nombre, apellido, teléfono y correo. Si el correo cambia, se envía verificación.";
                s.Response<Ok<UpdateProfileResponse>>(200, "Perfil actualizado");
                s.Response<BadRequest<string>>(400, "Datos inválidos");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<UpdateProfileResponse>, BadRequest<string>, UnauthorizedHttpResult>>
            ExecuteAsync(UpdateProfileRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(req.FirstName) || string.IsNullOrWhiteSpace(req.LastName))
            {
                return TypedResults.BadRequest("Nombre y apellido son requeridos");
            }

            var result = await profileService.UpdateProfileAsync(userId.Value, req.FirstName, req.LastName, req.PhoneNumber, req.Email, ct);
            if (!result.Success || result.User == null)
            {
                return TypedResults.BadRequest(result.Message);
            }

            var user = result.User;

            // Si el correo no está verificado, enviar email con token
            if (!user.EmailVerified)
            {
                var token = profileService.GenerateEmailVerificationToken(user);
                var appBaseUrl = Environment.GetEnvironmentVariable("APP_BASE_URL") ?? "http://localhost:5089";
                var verifyUrl = $"{appBaseUrl}/users/verify-email?token={Uri.EscapeDataString(token)}";
                var subject = "Verifica tu correo - Suntravel";
                var body = $"Hola {user.FirstName},\n\nPor favor verifica tu correo haciendo clic en el siguiente enlace:\n{verifyUrl}\n\nEste enlace expira en 24 horas.";

                // Enviar correo (si la config SMTP está disponible)
                try
                {
                    var emailRequest = new EmailRequest
                    {
                        FromName = "Suntravel",
                        FromEmail = "no-reply@suntravel.com",
                        ToName = user.FullName,
                        ToEmail = user.Email,
                        Subject = subject,
                        Body = body
                    };
                    await emailService.SendEmailAsync(emailRequest);
                }
                catch
                {
                    // Silenciar errores de envío para no bloquear actualización del perfil
                }
            }

            var response = new UpdateProfileResponse
            {
                Success = true,
                Message = result.Message,
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                EmailVerified = user.EmailVerified
            };

            return TypedResults.Ok(response);
        }
    }
}


