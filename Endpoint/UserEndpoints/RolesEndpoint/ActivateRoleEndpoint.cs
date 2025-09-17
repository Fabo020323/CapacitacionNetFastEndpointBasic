using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesRequest;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint
{
    [RequirePermission("ActivateRolesPermission", "roles", PermissionType.Other, 
                  Description = "Activar/desactivar roles")]
    public class ActivateRoleEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
     Endpoint<ActivateRoleRequest, Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("roles/activate");
            Summary(s =>
            {
                s.Summary = "Activar un rol";
                s.Description = "Activa un rol en el sistema (establece IsActive a true)";
                s.Response<Ok<StringResponse>>(200, "El rol fue activado exitosamente");
                s.Response<NotFound<string>>(404, "El rol no fue encontrado");
                s.Response<BadRequest<string>>(400, "El rol ya está activo o la petición es inválida");
            });
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>> 
            ExecuteAsync(ActivateRoleRequest req, CancellationToken ct)
        {
             var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "ActivateRolesPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            // Buscar el rol por ID
            var role = await dbContext.Roles
                .FirstOrDefaultAsync(r => r.Id == req.RoleId, ct);
                
            if (role == null)
            {
                return TypedResults.NotFound("Rol no encontrado");
            }

            // Verificar si ya está activo
            if (role.IsActive)
            {
                return TypedResults.BadRequest("El rol ya está activo");
            }

            // Activar el rol
            role.IsActive = true;

            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new StringResponse
            {
                Response = $"El rol '{role.Name}' ha sido activado exitosamente"
            });
        }
    }
}
