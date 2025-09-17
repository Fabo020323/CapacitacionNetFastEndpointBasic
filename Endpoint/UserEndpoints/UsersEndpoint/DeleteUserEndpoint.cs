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
    [RequirePermission("DeleteUserPermission", "users", PermissionType.Delete, 
                      Description = "Eliminar usuarios del sistema")]
    public class DeleteUserEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<DeleteUserRequest, Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Delete("users/{userId}");
            Summary(s =>
            {
                s.Summary = "Eliminar usuario del sistema";
                s.Description = "Elimina completamente un usuario del sistema. Esta acción es irreversible y eliminará todas las asignaciones de roles, solicitudes y datos asociados al usuario.";
                s.Response<Ok<StringResponse>>(200, "El usuario fue eliminado exitosamente");
                s.Response<NotFound<string>>(404, "El usuario no fue encontrado");
                s.Response<BadRequest<string>>(400, "No se puede eliminar el usuario o la petición es inválida");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
            ExecuteAsync(DeleteUserRequest req, CancellationToken ct)
        {
            var currentUserId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (currentUserId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(currentUserId.Value, "DeleteUserPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            try
            {
                // Verificar que no se esté intentando eliminar a sí mismo
                if (req.UserId == currentUserId.Value)
                {
                    return TypedResults.BadRequest("No puedes eliminar tu propia cuenta de usuario");
                }

                // Buscar el usuario con todas sus relaciones
                var user = await dbContext.Users
                    .Include(u => u.UserRoles)
                    .FirstOrDefaultAsync(u => u.Id == req.UserId, ct);

                if (user == null)
                {
                    return TypedResults.NotFound($"Usuario con ID {req.UserId} no encontrado");
                }

                // Verificar si es un usuario del sistema protegido
                if (IsProtectedSystemUser(user.Email))
                {
                    return TypedResults.BadRequest($"No se puede eliminar el usuario '{user.Email}' porque es un usuario del sistema protegido");
                }

                // Verificar si el usuario tiene solicitudes asociadas (por email, ya que RequestBase no tiene UserId)
                var hasRequests = await dbContext.RequestBases
                    .AnyAsync(r => r.Email == user.Email, ct);

                if (hasRequests)
                {
                    return TypedResults.BadRequest($"No se puede eliminar el usuario '{user.FullName}' porque tiene solicitudes asociadas. Primero elimine o transfiera las solicitudes.");
                }

                // Verificar si el usuario tiene reseñas asociadas
                var hasReviews = await dbContext.Reviews
                    .AnyAsync(r => r.UserId == user.Id, ct);

                if (hasReviews)
                {
                    return TypedResults.BadRequest($"No se puede eliminar el usuario '{user.FullName}' porque tiene reseñas asociadas. Primero elimine o transfiera las reseñas.");
                }

                // Eliminar todas las asignaciones de roles del usuario
                if (user.UserRoles.Any())
                {
                    dbContext.UserRoles.RemoveRange(user.UserRoles);
                }

                // Eliminar físicamente el usuario
                dbContext.Users.Remove(user);
                await dbContext.SaveChangesAsync(ct);

                return TypedResults.Ok(new StringResponse
                {
                    Response = $"El usuario '{user.FullName}' ({user.Email}) ha sido eliminado exitosamente del sistema"
                });
            }
            catch (Exception ex)
            {
                return TypedResults.BadRequest($"Error interno al eliminar el usuario: {ex.Message}");
            }
        }

        /// <summary>
        /// Verifica si un usuario es del sistema y está protegido contra eliminación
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
