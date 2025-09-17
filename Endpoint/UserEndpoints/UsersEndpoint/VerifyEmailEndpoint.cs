using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Suntravel.Services.UserProfile;
using Microsoft.AspNetCore.Authorization;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.UserEndpoints.UsersEndpoint
{
    [AllowAnonymous]
    public class VerifyEmailEndpoint(UserProfileService profileService) :
        EndpointWithoutRequest<Results<Ok<string>, BadRequest<string>>>
    {
        public override void Configure()
        {
            Get("/users/verify-email");
            Summary(s =>
            {
                s.Summary = "Verificación de correo";
                s.Description = "Confirma el correo electrónico a partir de un token firmado";
                s.Response<string>(200, "Correo verificado");
                s.Response<string>(400, "Token inválido o expirado");
            });
        }

        public override async Task<Results<Ok<string>, BadRequest<string>>>
            ExecuteAsync(CancellationToken ct)
        {
            var token = HttpContext.Request.Query["token"].ToString();
            if (string.IsNullOrWhiteSpace(token))
            {
                return TypedResults.BadRequest("Token es requerido");
            }

            var result = await profileService.VerifyEmailTokenAsync(token, ct);
            if (!result.Success)
            {
                return TypedResults.BadRequest(result.Message);
            }

            return TypedResults.Ok("Correo verificado correctamente");
        }
    }
}


