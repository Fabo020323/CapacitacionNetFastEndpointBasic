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
    [RequirePermission("DeleteRolePermission", "roles", PermissionType.Delete, 
                      Description = "Eliminar roles del sistema")]
    public class DeleteRoleEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<DeleteRoleRequest, Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Delete("roles/{roleId}");
            Summary(s =>
            {
                s.Summary = "Eliminar rol del sistema";
                s.Description = "Elimina completamente un rol del sistema. Esta acción es irreversible y eliminará todas las asignaciones de usuarios y permisos asociados al rol.";
                s.Response<Ok<StringResponse>>(200, "El rol fue eliminado exitosamente");
                s.Response<NotFound<string>>(404, "El rol no fue encontrado");
                s.Response<BadRequest<string>>(400, "No se puede eliminar el rol porque está en uso o la petición es inválida");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
            ExecuteAsync(DeleteRoleRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "DeleteRolePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            try
            {
                // Buscar el rol con todas sus relaciones
                var role = await dbContext.Roles
                    .Include(r => r.UserRoles)
                    .Include(r => r.RolePermissions)
                    .FirstOrDefaultAsync(r => r.Id == req.RoleId, ct);

                if (role == null)
                {
                    return TypedResults.NotFound($"Rol con ID {req.RoleId} no encontrado");
                }

                // Verificar si el rol está siendo usado por usuarios
                if (role.UserRoles.Any())
                {
                    var usersCount = role.UserRoles.Count;
                    return TypedResults.BadRequest($"No se puede eliminar el rol '{role.Name}' porque está asignado a {usersCount} usuario(s). Primero elimine las asignaciones de usuarios.");
                }

                // Verificar si el rol tiene permisos asignados
                if (role.RolePermissions.Any())
                {
                    var permissionsCount = role.RolePermissions.Count;
                    return TypedResults.BadRequest($"No se puede eliminar el rol '{role.Name}' porque tiene {permissionsCount} permiso(s) asignado(s). Primero elimine los permisos del rol.");
                }

                // Verificar si es un rol del sistema (opcional - puedes ajustar esta lógica)
                if (role.Name.Equals("SuperAdmin", StringComparison.OrdinalIgnoreCase) || 
                    role.Name.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    return TypedResults.BadRequest($"No se puede eliminar el rol '{role.Name}' porque es un rol del sistema protegido");
                }

                // Eliminar físicamente el rol
                dbContext.Roles.Remove(role);
                await dbContext.SaveChangesAsync(ct);

                return TypedResults.Ok(new StringResponse
                {
                    Response = $"El rol '{role.Name}' ha sido eliminado exitosamente del sistema"
                });
            }
            catch (Exception ex)
            {
                return TypedResults.BadRequest($"Error interno al eliminar el rol: {ex.Message}");
            }
        }
    }
}
