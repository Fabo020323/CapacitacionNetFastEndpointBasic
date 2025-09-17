using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Models.Users;
using Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesRequest;
using Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesResponse;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;

namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint
{
    [RequirePermission("AsignPermissionToRolesPermission", "roles", PermissionType.Other, 
                  Description = "Asignar permisos a roles")]
    public class AsignPermissionToRoleEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<AsignPermissionToRoleRequest, Results<Ok<AsignPermissionToRoleResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("/roles/assign-permission");
            Summary(s =>
            {
                s.Summary = "Asignar permiso a rol";
                s.Description = "Asigna un permiso específico a un rol existente";
                s.Response<Ok<AsignPermissionToRoleResponse>>(200, "Permiso asignado exitosamente al rol");
                s.Response<NotFound<string>>(404, "El rol o el permiso no fueron encontrados");
                s.Response<BadRequest<string>>(400, "El permiso ya está asignado al rol o datos inválidos");
            });
        }

        public override async Task<Results<Ok<AsignPermissionToRoleResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult  >>
            ExecuteAsync(AsignPermissionToRoleRequest req, CancellationToken ct)
        {
             var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "AsignPermissionToRolesPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            // Validar que los IDs sean válidos
            if (req.RoleId <= 0 || req.PermissionId <= 0)
            {
                return TypedResults.BadRequest("Los IDs del rol y permiso deben ser válidos.");
            }

            // Buscar el rol
            var role = await dbContext.Roles
                .Include(r => r.RolePermissions)
                .FirstOrDefaultAsync(r => r.Id == req.RoleId, ct);

            if (role == null)
            {
                return TypedResults.NotFound("Rol no encontrado.");
            }

            // Buscar el permiso
            var permission = await dbContext.Persmisions
                .FirstOrDefaultAsync(p => p.Id == req.PermissionId, ct);

            if (permission == null)
            {
                return TypedResults.NotFound("Permiso no encontrado.");
            }

            // Verificar si la relación ya existe
            var existingRelation = await dbContext.RolePermissions
                .FirstOrDefaultAsync(rp => rp.RoleId == req.RoleId && rp.PermissionId == req.PermissionId, ct);

            if (existingRelation != null)
            {
                return TypedResults.BadRequest($"El permiso '{permission.Name}' ya está asignado al rol '{role.Name}'.");
            }

            // Crear la nueva relación
            var rolePermission = new RolePermission
            {
                RoleId = req.RoleId,
                PermissionId = req.PermissionId,
                AssignedAt = DateTime.UtcNow
            };

            dbContext.RolePermissions.Add(rolePermission);
            await dbContext.SaveChangesAsync(ct);

            // Preparar la respuesta
            var response = new AsignPermissionToRoleResponse
            {
                RoleId = role.Id,
                RoleName = role.Name,
                PermissionId = permission.Id,
                PermissionName = permission.Name,
                AssignedAt = rolePermission.AssignedAt,
                Message = $"El permiso '{permission.Name}' ha sido asignado exitosamente al rol '{role.Name}'"
            };

            return TypedResults.Ok(response);
        }
    }
}
