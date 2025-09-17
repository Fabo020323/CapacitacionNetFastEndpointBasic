using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Suntravel.Endpoint.AuthEndpoints.AuthRequest;
using Suntravel.Endpoint.AuthEndpoints.AuthResponse;
using Suntravel.Services.AuthServices;
using Suntravel.Services.AuthServices.AuthRequest;

namespace Suntravel.Endpoint.AuthEndpoints
{
    public class LoginEndpoint(AuthService authService) :
        Endpoint<LoginUserRequest, Results<Ok<LoginUserResponse>, BadRequest<LoginUserResponse>>>
    {
        public override void Configure()
        {
            Post("/auth/login");
            AllowAnonymous();
            Summary(s =>
            {
                s.Summary = "Iniciar sesión";
                s.Description = "Autentica un usuario y devuelve un token JWT";
            });
        }

        public override async Task<Results<Ok<LoginUserResponse>, BadRequest<LoginUserResponse>>>
            ExecuteAsync(LoginUserRequest req, CancellationToken ct)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            {
                return TypedResults.BadRequest(new LoginUserResponse
                {
                    Success = false,
                    Message = "Email y contraseña son requeridos"
                });
            }

            // Llamar al servicio de autenticación
            var loginRequest = new LoginRequest
            {
                Email = req.Email,
                Password = req.Password
            };

            var result = await authService.LoginAsync(loginRequest);

            if (result.Success)
            {
                return TypedResults.Ok(new LoginUserResponse
                {
                    Success = true,
                    Message = result.Message,
                    Token = result.Token,
                    User = result.User,
                    ExpiresAt = result.ExpiresAt
                });
            }
            else
            {
                return TypedResults.BadRequest(new LoginUserResponse
                {
                    Success = false,
                    Message = result.Message
                });
            }
        }
    }
}

