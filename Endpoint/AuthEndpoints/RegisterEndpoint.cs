using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Suntravel.Services.AuthServices;
using Suntravel.Endpoint.AuthEndpoints.AuthRequest;
using Suntravel.Endpoint.AuthEndpoints.AuthResponse;
using Suntravel.Services.AuthServices.AuthRequest;
using Suntravel.Services.EmailVerificationService;
using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.AuthEndpoints
{
    public class RegisterEndpoint(AuthService authService, IEmailVerificationService emailVerificationService) :
    Endpoint<RegisterUserRequest, Results<Ok<RegisterUserResponse>, BadRequest<RegisterUserResponse>>>
    {
        public override void Configure()
        {
            Post("/auth/register");
            AllowAnonymous();
            Summary(s =>
            {
                s.Summary = "Registrar nuevo usuario";
                s.Description = "Crea una nueva cuenta de usuario en el sistema Suntravel";
            });
        }

        public override async Task<Results<Ok<RegisterUserResponse>, BadRequest<RegisterUserResponse>>>
         ExecuteAsync(RegisterUserRequest req, CancellationToken ct)
        {
            // Validaciones básicas
            if (!IsValidEmail(req.Email))
            {
                return TypedResults.BadRequest(new RegisterUserResponse
                {
                    Success = false,
                    Message = "Email no válido"
                });
            }

            if (req.Password.Length < 6)
            {
                return TypedResults.BadRequest(new RegisterUserResponse
                {
                    Success = false,
                    Message = "La contraseña debe tener al menos 6 caracteres"
                });
            }

            if (string.IsNullOrWhiteSpace(req.FirstName) || string.IsNullOrWhiteSpace(req.LastName))
            {
                return TypedResults.BadRequest(new RegisterUserResponse
                {
                    Success = false,
                    Message = "Nombre y apellido son requeridos"
                });
            }

            // Llamar al servicio de autenticación
            var registerRequest = new RegisterRequest
            {
                Email = req.Email,
                Password = req.Password,
                FirstName = req.FirstName,
                LastName = req.LastName,
                PhoneNumber = req.PhoneNumber
            };

            var result = await authService.RegisterUserAsync(registerRequest);

            if (result.Success)
            {
                // Enviar email de verificación
                try
                {
                    if (result.User != null)
                    {
                        await emailVerificationService.SendVerificationEmailAsync(result.User.Id);
                    }
                }
                catch (Exception ex)
                {
                    // Log del error pero no fallar el registro
                    // En un sistema de producción, usar un logger apropiado
                    Console.WriteLine($"Error al enviar email de verificación: {ex.Message}");
                }

                return TypedResults.Ok(new RegisterUserResponse
                {
                    Success = true,
                    Message = "Usuario registrado exitosamente. Se ha enviado un email de verificación a tu correo electrónico.",
                    User = result.User,
                    Token = result.Token
                });
            }
            else
            {
                return TypedResults.BadRequest(new RegisterUserResponse
                {
                    Success = false,
                    Message = result.Message
                });
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var emailAttribute = new EmailAddressAttribute();
                return emailAttribute.IsValid(email);
            }
            catch
            {
                return false;
            }
        }
    }
}