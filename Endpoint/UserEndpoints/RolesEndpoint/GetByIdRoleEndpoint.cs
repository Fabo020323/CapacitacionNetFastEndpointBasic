using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
using Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesRequest;
using Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesResponse;
using Suntravel.Utils.Authorization;
namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint
{
    [RequirePermission("ViewRolesPermission", "Roles", PermissionType.ViewDetails)]
    public class GetByIdRoleEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
     Endpoint<GetByIdRoleRequest, Results<Ok<GetByIdRoleResponse>, NotFound<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("roles/{roleId}");
            Summary(s =>
            {
                s.Summary = "Obtener rol por ID";
                s.Description = "Obtiene un rol específico por su ID incluyendo sus permisos";
                s.Response<Ok<GetByIdRoleResponse>>(200, "Rol encontrado exitosamente");
                s.Response<NotFound<string>>(404, "El rol no fue encontrado");
            });
        }

        public override async Task<Results<Ok<GetByIdRoleResponse>, NotFound<string>, UnauthorizedHttpResult>> 
            ExecuteAsync(GetByIdRoleRequest req, CancellationToken ct)
        {
             var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "ViewRolesPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            // Buscar el rol por ID incluyendo permisos
            var role = await dbContext.Roles
                .Include(r => r.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
                .Include(r => r.UserRoles)
                .FirstOrDefaultAsync(r => r.Id == req.RoleId, ct);
                
            if (role == null)
            {
                return TypedResults.NotFound("Rol no encontrado");
            }

            var response = new GetByIdRoleResponse
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description,
                CreatedAt = role.CreatedAt,
                IsActive = role.IsActive,
                UsersCount = role.UserRoles.Count,
                Permissions = role.RolePermissions.Select(rp => new PermissionDto
                {
                    Id = rp.Permission.Id,
                    Name = rp.Permission.Name,
                    Description = rp.Permission.Description,
                    Type = rp.Permission.Type.ToString(),
                    Resource = rp.Permission.Resource,
                    AssignedAt = rp.AssignedAt
                }).ToList()
            };

            return TypedResults.Ok(response);
        }
    }
}
