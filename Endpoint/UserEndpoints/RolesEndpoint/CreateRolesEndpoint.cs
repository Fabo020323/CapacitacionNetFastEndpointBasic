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
    [RequirePermission("CreateRolePermission", "roles", PermissionType.Create, 
                  Description = "Crear nuevos roles")]
    public class CreateRolesEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
     Endpoint<CreateRolesRequest, Results<Ok<CreateRolesResponse>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("/roles");
            Summary(s =>
            {
                s.Summary = "Crear un nuevo rol";
                s.Description = "Crea un nuevo rol en el sistema";
            });
        }

        public override async Task<Results<Ok<CreateRolesResponse>, BadRequest<string>, UnauthorizedHttpResult>>
            ExecuteAsync(CreateRolesRequest req, CancellationToken ct)
        {
            //Autorización
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "CreateRolePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(req.Name))
            {
                return TypedResults.BadRequest("El nombre del rol es requerido.");
            }

            // Verificar si el rol ya existe
            var existingRole = await dbContext.Roles
                .FirstOrDefaultAsync(r => r.Name == req.Name, ct);

            if (existingRole != null)
            {
                return TypedResults.BadRequest("El rol ya existe.");
            }

            // Crear el nuevo rol
            var newRole = new Role
            {
                Name = req.Name,
                Description = req.Description,
                CreatedAt = DateTime.UtcNow,
                IsActive = false
            };

            dbContext.Roles.Add(newRole);
            await dbContext.SaveChangesAsync(ct);

            var response = new CreateRolesResponse
            {
                Id = newRole.Id,
                Name = newRole.Name,
                Description = newRole.Description,
                CreatedAt = newRole.CreatedAt,
                IsActive = newRole.IsActive
            };

            return TypedResults.Ok(response);
        }
    }
}