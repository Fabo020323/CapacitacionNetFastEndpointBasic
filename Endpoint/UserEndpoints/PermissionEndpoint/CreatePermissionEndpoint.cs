using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Models.Users;
using Suntravel.Endpoint.UserEndpoints.PermissionEndpoint.PermissionRequest;
using Suntravel.Endpoint.UserEndpoints.PermissionEndpoint.PermissionResponse;

namespace Suntravel.Endpoint.UserEndpoints.PermissionEndpoint
{
    public class CreatePermissionEndpoint(SuntravelDbContext dbContext) :
     Endpoint<CreatePermissionRequest, Results<Ok<CreatePermissionResponse>, BadRequest<string>>>
    {
        public override void Configure()
        {
            Post("/permissions");
            AllowAnonymous();
            Summary(s =>
            {
                s.Summary = "Crear un nuevo permiso";
                s.Description = "Crea un nuevo permiso en el sistema";
            });
        }

        public override async Task<Results<Ok<CreatePermissionResponse>, BadRequest<string>>>
            ExecuteAsync(CreatePermissionRequest req, CancellationToken ct)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(req.Name))
            {
                return TypedResults.BadRequest("El nombre del permiso es requerido.");
            }

            // Verificar si el permiso ya existe
            var existingPermission = await dbContext.Persmisions
                .FirstOrDefaultAsync(p => p.Name == req.Name, ct);

            if (existingPermission != null)
            {
                return TypedResults.BadRequest("El permiso ya existe.");
            }

            // Crear el nuevo permiso
            var newPermission = new Permission
            {
                Name = req.Name,
                Description = req.Description,
                Type = req.Type,
                Resource = req.Resource ?? string.Empty
            };

            dbContext.Persmisions.Add(newPermission);
            await dbContext.SaveChangesAsync(ct);

            var response = new CreatePermissionResponse
            {
                Id = newPermission.Id,
                Name = newPermission.Name,
                Description = newPermission.Description,
                Type = newPermission.Type.ToString(),
                Resource = newPermission.Resource,
            };

            return TypedResults.Ok(response);
        }
    }
}
