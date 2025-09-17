using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.UserEndpoints.PermissionEndpoint.PermissionRequest;
using Suntravel.Endpoint.UserEndpoints.PermissionEndpoint.PermissionResponse;
using Suntravel.Utils.Extensions;

namespace Suntravel.Endpoint.UserEndpoints.PermissionEndpoint
{
    public class UpdatePermissionEndpoint(SuntravelDbContext dbContext) :
     Endpoint<UpdatePermissionRequest, Results<Ok<UpdatePermissionResponse>, NotFound<string>, BadRequest<string>>>
    {
        public override void Configure()
        {
            Put("/permissions/{permissionId}");
            AllowAnonymous();
            Summary(s =>
            {
                s.Summary = "Actualizar un permiso";
                s.Description = "Actualiza los datos de un permiso existente";
            });
        }

        public override async Task<Results<Ok<UpdatePermissionResponse>, NotFound<string>, BadRequest<string>>>
            ExecuteAsync(UpdatePermissionRequest req, CancellationToken ct)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(req.Name))
            {
                return TypedResults.BadRequest("El nombre del permiso es requerido.");
            }

            // Buscar el permiso existente
            var permission = await dbContext.Persmisions
                .FirstOrDefaultAsync(p => p.Id == req.PermissionId, ct);

            if (permission == null)
            {
                return TypedResults.NotFound("Permiso no encontrado.");
            }

            // Verificar si ya existe otro permiso con el mismo nombre
            var existingPermission = await dbContext.Persmisions
                .FirstOrDefaultAsync(p => p.Name == req.Name && p.Id != req.PermissionId, ct);

            if (existingPermission != null)
            {
                return TypedResults.BadRequest("Ya existe otro permiso con este nombre.");
            }

            // Actualizar los datos del permiso
           if (StringValidationExtensions.IsValidString(req.Name))
            {
                permission.Name = req.Name;
            }

            if (StringValidationExtensions.IsValidString(req.Description))
            {
                permission.Description = req.Description;
            }

            if (StringValidationExtensions.ShouldUpdateEnum(req.Type))
            {
                permission.Type = req.Type!.Value;
            }

            if (StringValidationExtensions.IsValidString(req.Resource))
            {
                permission.Resource = req.Resource!;
            }

            await dbContext.SaveChangesAsync(ct);

            var response = new UpdatePermissionResponse
            {
                Id = permission.Id,
                Name = permission.Name,
                Description = permission.Description,
                Type = permission.Type.ToString(),
                Resource = permission.Resource,
            };

            return TypedResults.Ok(response);
        }
    }
}
