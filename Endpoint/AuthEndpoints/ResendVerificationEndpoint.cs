using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.AuthEndpoints.AuthRequest;
using Suntravel.Endpoint.AuthEndpoints.AuthResponse;
using Suntravel.Services.EmailVerificationService;

namespace Suntravel.Endpoint.AuthEndpoints
{
    /// <summary>
    /// Endpoint para reenviar email de verificación
    /// </summary>
    public class ResendVerificationEndpoint(SuntravelDbContext dbContext, IEmailVerificationService emailVerificationService) :
        Endpoint<ResendVerificationRequest, Results<Ok<ResendVerificationResponse>, BadRequest<ResendVerificationResponse>, NotFound<ResendVerificationResponse>>>
    {
        public override void Configure()
        {
            Post("/auth/resend-verification");
            AllowAnonymous();
            Summary(s =>
            {
                s.Summary = "Reenviar email de verificación";
                s.Description = "Reenvía el email de verificación a un usuario";
                s.Response<Ok<ResendVerificationResponse>>(200, "Email de verificación reenviado exitosamente");
                s.Response<BadRequest<ResendVerificationResponse>>(400, "Datos inválidos o usuario ya verificado");
                s.Response<NotFound<ResendVerificationResponse>>(404, "Usuario no encontrado");
            });
        }

        public override async Task<Results<Ok<ResendVerificationResponse>, BadRequest<ResendVerificationResponse>, NotFound<ResendVerificationResponse>>>
            ExecuteAsync(ResendVerificationRequest req, CancellationToken ct)
        {
            try
            {
                // Buscar usuario por email
                var user = await dbContext.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == req.Email.ToLower(), ct);

                if (user == null)
                {
                    return TypedResults.NotFound(new ResendVerificationResponse
                    {
                        Success = false,
                        Message = "No se encontró un usuario con este email. Verifica que el email sea correcto."
                    });
                }

                // Verificar si ya está verificado
                if (user.EmailVerified)
                {
                    return TypedResults.BadRequest(new ResendVerificationResponse
                    {
                        Success = false,
                        Message = "Este usuario ya está verificado. No es necesario reenviar el email de verificación.",
                        AlreadyVerified = true
                    });
                }

                // Reenviar email de verificación
                var result = await emailVerificationService.ResendVerificationEmailAsync(user.Id);

                if (!result)
                {
                    return TypedResults.BadRequest(new ResendVerificationResponse
                    {
                        Success = false,
                        Message = "Error al reenviar el email de verificación. Por favor, intenta nuevamente más tarde."
                    });
                }

                return TypedResults.Ok(new ResendVerificationResponse
                {
                    Success = true,
                    Message = "Email de verificación reenviado exitosamente. Revisa tu bandeja de entrada y carpeta de spam.",
                    AlreadyVerified = false
                });
            }
            catch (Exception ex)
            {
                return TypedResults.BadRequest(new ResendVerificationResponse
                {
                    Success = false,
                    Message = "Error interno del servidor. Por favor, intenta nuevamente más tarde."
                });
            }
        }
    }
}
