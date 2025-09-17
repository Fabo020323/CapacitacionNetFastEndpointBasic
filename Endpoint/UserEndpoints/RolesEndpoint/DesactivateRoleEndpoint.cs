using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
using Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesRequest;
using Suntravel.Utils.Authorization;
using Suntravel.Utils.Commons;

namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint
{
    [RequirePermission("DesactivateRolePermission", "Roles", PermissionType.Edit)]
    public class DesactivateRoleEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
     Endpoint<DesactivateRoleRequest, Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>,UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("roles/desactivate");
            Summary(s =>
            {
                s.Summary = "Desactivar un rol";
                s.Description = "Desactiva un rol en el sistema (establece IsActive a false)";
                s.Response<Ok<StringResponse>>(200, "El rol fue desactivado exitosamente");
                s.Response<NotFound<string>>(404, "El rol no fue encontrado");
                s.Response<BadRequest<string>>(400, "El rol ya está inactivo o la petición es inválida");
            });
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>,UnauthorizedHttpResult>> 
            ExecuteAsync(DesactivateRoleRequest req, CancellationToken ct)
        {
             var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "DesactivateRolePermission");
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

            // Verificar si ya está inactivo
            if (!role.IsActive)
            {
                return TypedResults.BadRequest("El rol ya está inactivo");
            }

            // Desactivar el rol
            role.IsActive = false;

            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new StringResponse
            {
                Response = $"El rol '{role.Name}' ha sido desactivado exitosamente"
            });
        }
    }
}
