using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.UserEndpoints.PermissionEndpoint.PermissionRequest;
using Suntravel.Utils.Commons;

namespace Suntravel.Endpoint.UserEndpoints.PermissionEndpoint
{
    public class DeletePermissionEndpoint(SuntravelDbContext dbContext) :
     Endpoint<DeletePermissionRequest, Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>>>
    {
        public override void Configure()
        {
            Delete("/permissions/{permissionId}");
            AllowAnonymous();
            Summary(s =>
            {
                s.Summary = "Eliminar un permiso";
                s.Description = "Elimina físicamente un permiso del sistema (eliminación permanente)";
                s.Response<Ok<StringResponse>>(200, "Permiso eliminado exitosamente");
                s.Response<NotFound<string>>(404, "El permiso no fue encontrado");
                s.Response<BadRequest<string>>(400, "No se puede eliminar el permiso porque está en uso");
            });
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>>>
            ExecuteAsync(DeletePermissionRequest req, CancellationToken ct)
        {
            // Buscar el permiso con sus relaciones
            var permission = await dbContext.Persmisions
                .Include(p => p.RolePermissions)
                .FirstOrDefaultAsync(p => p.Id == req.PermissionId, ct);

            if (permission == null)
            {
                return TypedResults.NotFound("Permiso no encontrado");
            }

            // Verificar si el permiso está siendo usado por algún rol
            if (permission.RolePermissions.Any())
            {
                var rolesCount = permission.RolePermissions.Count;
                return TypedResults.BadRequest($"No se puede eliminar el permiso porque está asignado a {rolesCount} rol(es). Primero elimine las asignaciones.");
            }

            // Eliminar físicamente el permiso
            dbContext.Persmisions.Remove(permission);
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new StringResponse
            {
                Response = $"El permiso '{permission.Name}' ha sido eliminado exitosamente"
            });
        }
    }
}
