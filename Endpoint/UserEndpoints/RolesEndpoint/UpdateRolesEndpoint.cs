using Suntravel.Data;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
using FastEndpoints;
using Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesResponse;
using Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesRequest;
using Microsoft.AspNetCore.Http.HttpResults;
using Suntravel.Utils.Authorization;
namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint
{
    [RequirePermission("UpdateRolePermission", "Roles", PermissionType.Edit)]
    public class UpdateRolesEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
    Endpoint<UpdateRolesRequest,Results<Ok<UpdateRolesResponse>,NotFound<string>,BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("/roles");
            Summary(s =>
            {
                s.Summary = "Actualizar un rol existente";
                s.Description = "Actualiza los detalles de un rol existente en el sistema";
            });
        }

        public override async Task<Results<Ok<UpdateRolesResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
            ExecuteAsync(UpdateRolesRequest req, CancellationToken ct)
        {
             var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "UpdateRolePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            // Buscar el rol por ID
            var existingRole = await dbContext.Roles.FindAsync(new object[] { req.Id }, ct);

            if (existingRole == null)
            {
                return TypedResults.NotFound("El rol no fue encontrado.");
            }

            // Actualizar los campos si se proporcionan
            if (!string.IsNullOrWhiteSpace(req.Name))
            {
                existingRole.Name = req.Name;
            }

            if (req.Description != null)
            {
                existingRole.Description = req.Description;
            }

            if (req.IsActive.HasValue)
            {
                existingRole.IsActive = req.IsActive.Value;
            }

            // Guardar los cambios en la base de datos
            await dbContext.SaveChangesAsync(ct);

            var response = new UpdateRolesResponse
            {
                Id = existingRole.Id,
                Name = existingRole.Name,
                Description = existingRole.Description ?? string.Empty,
                CreatedAt = existingRole.CreatedAt,
                IsActive = existingRole.IsActive
            };

            return TypedResults.Ok(response);
        }
    }
}