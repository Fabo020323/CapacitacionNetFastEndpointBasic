using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
using Suntravel.Endpoint.UserEndpoints.UsersEndpoint.UsersRequest;
using Suntravel.Utils.Authorization;
using Suntravel.Utils.Commons;

namespace Suntravel.Endpoint.UserEndpoints.UsersEndpoint
{
    [RequirePermission("RemoveRoleFromUserPermission", "users", PermissionType.Edit, 
                      Description = "Quitar roles de usuarios")]
    public class RemoveRoleFromUserEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<RemoveRoleFromUserRequest, Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Delete("users/{userId}/roles/{roleId}");
            Summary(s =>
            {
                s.Summary = "Quitar rol de un usuario";
                s.Description = "Remueve un rol específico de un usuario. Esta acción solo afecta la relación entre el usuario y el rol, no elimina el rol del sistema.";
                s.Response<Ok<StringResponse>>(200, "El rol fue removido del usuario exitosamente");
                s.Response<NotFound<string>>(404, "El usuario, rol o asignación no fue encontrado");
                s.Response<BadRequest<string>>(400, "No se puede quitar el rol o la petición es inválida");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
            ExecuteAsync(RemoveRoleFromUserRequest req, CancellationToken ct)
        {
            var currentUserId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (currentUserId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(currentUserId.Value, "RemoveRoleFromUserPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            try
            {
                // Verificar si el usuario existe
                var user = await dbContext.Users
                    .Include(u => u.UserRoles)
                    .FirstOrDefaultAsync(u => u.Id == req.UserId, ct);

                if (user == null)
                {
                    return TypedResults.NotFound($"Usuario con ID {req.UserId} no encontrado");
                }

                // Verificar si el rol existe
                var role = await dbContext.Roles
                    .FirstOrDefaultAsync(r => r.Id == req.RoleId, ct);

                if (role == null)
                {
                    return TypedResults.NotFound($"Rol con ID {req.RoleId} no encontrado");
                }

                // Buscar la asignación del rol al usuario
                var userRole = user.UserRoles
                    .FirstOrDefault(ur => ur.RoleId == req.RoleId);

                if (userRole == null)
                {
                    return TypedResults.NotFound($"El usuario '{user.FullName}' no tiene asignado el rol '{role.Name}'");
                }

                // Verificar si es un rol crítico del sistema
                if (IsCriticalSystemRole(role.Name))
                {
                    return TypedResults.BadRequest($"No se puede remover el rol '{role.Name}' porque es un rol crítico del sistema");
                }

                // Verificar si el usuario se quedaría sin roles
                if (user.UserRoles.Count == 1)
                {
                    return TypedResults.BadRequest($"No se puede remover el rol '{role.Name}' porque es el único rol asignado al usuario '{user.FullName}'. Un usuario debe tener al menos un rol.");
                }

                // Verificar si es un usuario del sistema protegido
                if (IsProtectedSystemUser(user.Email))
                {
                    return TypedResults.BadRequest($"No se puede modificar los roles del usuario '{user.Email}' porque es un usuario del sistema protegido");
                }

                // Remover la asignación del rol al usuario
                dbContext.UserRoles.Remove(userRole);
                await dbContext.SaveChangesAsync(ct);

                return TypedResults.Ok(new StringResponse
                {
                    Response = $"El rol '{role.Name}' ha sido removido exitosamente del usuario '{user.FullName}'"
                });
            }
            catch (Exception ex)
            {
                return TypedResults.BadRequest($"Error interno al remover el rol del usuario: {ex.Message}");
            }
        }

        /// <summary>
        /// Verifica si un rol es crítico del sistema y no debe ser removido
        /// </summary>
        private static bool IsCriticalSystemRole(string roleName)
        {
            var criticalRoles = new[]
            {
                "SuperAdmin",
                "SystemAdmin",
                "Root"
            };

            return criticalRoles.Contains(roleName, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Verifica si un usuario es del sistema y está protegido contra modificaciones
        /// </summary>
        private static bool IsProtectedSystemUser(string email)
        {
            var protectedEmails = new[]
            {
                "admin@suntravels.com",
                "superadmin@suntravels.com",
                "system@suntravels.com",
                "root@suntravels.com"
            };

            return protectedEmails.Contains(email.ToLowerInvariant());
        }
    }
}
