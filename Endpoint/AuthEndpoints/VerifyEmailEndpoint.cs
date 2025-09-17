using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Suntravel.Endpoint.AuthEndpoints.AuthRequest;
using Suntravel.Endpoint.AuthEndpoints.AuthResponse;
using Suntravel.Services.EmailVerificationService;

namespace Suntravel.Endpoint.AuthEndpoints
{
    /// <summary>
    /// Endpoint para verificar email de usuario
    /// </summary>
    public class VerifyEmailEndpoint(IEmailVerificationService emailVerificationService) :
        Endpoint<VerifyEmailRequest, Results<Ok<VerifyEmailResponse>, BadRequest<VerifyEmailResponse>, NotFound<VerifyEmailResponse>>>
    {
        public override void Configure()
        {
            Post("/auth/verify-email");
            AllowAnonymous();
            Summary(s =>
            {
                s.Summary = "Verificar email de usuario";
                s.Description = "Verifica la cuenta de usuario usando el token recibido por email";
                s.Response<Ok<VerifyEmailResponse>>(200, "Email verificado exitosamente");
                s.Response<BadRequest<VerifyEmailResponse>>(400, "Token inválido o expirado");
                s.Response<NotFound<VerifyEmailResponse>>(404, "Token no encontrado");
            });
        }

        public override async Task<Results<Ok<VerifyEmailResponse>, BadRequest<VerifyEmailResponse>, NotFound<VerifyEmailResponse>>>
            ExecuteAsync(VerifyEmailRequest req, CancellationToken ct)
        {
            try
            {
                // Validar token
                var isValid = await emailVerificationService.IsTokenValidAsync(req.Token);
                if (!isValid)
                {
                    return TypedResults.BadRequest(new VerifyEmailResponse
                    {
                        Success = false,
                        Message = "El token de verificación es inválido o ha expirado. Por favor, solicita un nuevo enlace de verificación."
                    });
                }

                // Obtener usuario por token
                var user = await emailVerificationService.GetUserByTokenAsync(req.Token);
                if (user == null)
                {
                    return TypedResults.NotFound(new VerifyEmailResponse
                    {
                        Success = false,
                        Message = "Token no encontrado. Por favor, solicita un nuevo enlace de verificación."
                    });
                }

                // Verificar si ya está verificado
                if (user.EmailVerified)
                {
                    return TypedResults.Ok(new VerifyEmailResponse
                    {
                        Success = true,
                        Message = "Tu cuenta ya estaba verificada anteriormente.",
                        AlreadyVerified = true,
                        UserName = user.FullName
                    });
                }

                // Verificar token
                var verificationResult = await emailVerificationService.VerifyTokenAsync(req.Token);
                if (!verificationResult)
                {
                    return TypedResults.BadRequest(new VerifyEmailResponse
                    {
                        Success = false,
                        Message = "Error al verificar el token. Por favor, intenta nuevamente o solicita un nuevo enlace."
                    });
                }

                return TypedResults.Ok(new VerifyEmailResponse
                {
                    Success = true,
                    Message = "¡Email verificado exitosamente! Ya puedes disfrutar de todos los servicios de SunTravels.",
                    AlreadyVerified = false,
                    UserName = user.FullName
                });
            }
            catch (Exception ex)
            {
                return TypedResults.BadRequest(new VerifyEmailResponse
                {
                    Success = false,
                    Message = "Error interno del servidor. Por favor, intenta nuevamente más tarde."
                });
            }
        }
    }
}
