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
    [RequirePermission("RemovePermissionFromRolePermission", "roles", PermissionType.Edit, 
                      Description = "Quitar permisos de roles")]
    public class RemovePermissionFromRoleEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<RemovePermissionFromRoleRequest, Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Delete("roles/{roleId}/permissions/{permissionId}");
            Summary(s =>
            {
                s.Summary = "Quitar permiso de un rol";
                s.Description = "Remueve un permiso específico de un rol. Esta acción solo afecta la relación entre el rol y el permiso, no elimina el permiso del sistema.";
                s.Response<Ok<StringResponse>>(200, "El permiso fue removido del rol exitosamente");
                s.Response<NotFound<string>>(404, "El rol, permiso o asignación no fue encontrado");
                s.Response<BadRequest<string>>(400, "La petición es inválida");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
            ExecuteAsync(RemovePermissionFromRoleRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "RemovePermissionFromRolePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            try
            {
                // Verificar si el rol existe
                var role = await dbContext.Roles
                    .Include(r => r.RolePermissions)
                    .FirstOrDefaultAsync(r => r.Id == req.RoleId, ct);

                if (role == null)
                {
                    return TypedResults.NotFound($"Rol con ID {req.RoleId} no encontrado");
                }

                // Verificar si el permiso existe
                var permission = await dbContext.Persmisions
                    .FirstOrDefaultAsync(p => p.Id == req.PermissionId, ct);

                if (permission == null)
                {
                    return TypedResults.NotFound($"Permiso con ID {req.PermissionId} no encontrado");
                }

                // Buscar la asignación del permiso al rol
                var rolePermission = role.RolePermissions
                    .FirstOrDefault(rp => rp.PermissionId == req.PermissionId);

                if (rolePermission == null)
                {
                    return TypedResults.NotFound($"El rol '{role.Name}' no tiene asignado el permiso '{permission.Name}'");
                }

                // Verificar si es un permiso crítico del sistema (opcional)
                if (IsCriticalSystemPermission(permission.Name))
                {
                    return TypedResults.BadRequest($"No se puede remover el permiso '{permission.Name}' porque es un permiso crítico del sistema");
                }

                // Remover la asignación del permiso al rol
                dbContext.RolePermissions.Remove(rolePermission);
                await dbContext.SaveChangesAsync(ct);

                return TypedResults.Ok(new StringResponse
                {
                    Response = $"El permiso '{permission.Name}' ha sido removido exitosamente del rol '{role.Name}'"
                });
            }
            catch (Exception ex)
            {
                return TypedResults.BadRequest($"Error interno al remover el permiso del rol: {ex.Message}");
            }
        }

        /// <summary>
        /// Verifica si un permiso es crítico del sistema y no debe ser removido
        /// </summary>
        private static bool IsCriticalSystemPermission(string permissionName)
        {
            var criticalPermissions = new[]
            {
                "DeleteRolePermission",
                "RemovePermissionFromRolePermission",
                "AsignPermissionToRolePermission",
                "CreateRolePermission",
                "UpdateRolePermission"
            };

            return criticalPermissions.Contains(permissionName, StringComparer.OrdinalIgnoreCase);
        }
    }
}
