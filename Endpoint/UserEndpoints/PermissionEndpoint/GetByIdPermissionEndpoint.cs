using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.UserEndpoints.PermissionEndpoint.PermissionRequest;
using Suntravel.Endpoint.UserEndpoints.PermissionEndpoint.PermissionResponse;

namespace Suntravel.Endpoint.UserEndpoints.PermissionEndpoint
{
    public class GetByIdPermissionEndpoint(SuntravelDbContext dbContext) :
     Endpoint<GetByIdPermissionRequest, Results<Ok<GetByIdPermissionResponse>, NotFound<string>>>
    {
        public override void Configure()
        {
            Get("permissions/{permissionId}");
            AllowAnonymous();
            Summary(s =>
            {
                s.Summary = "Obtener permiso por ID";
                s.Description = "Obtiene un permiso específico por su ID incluyendo sus roles asignados";
                s.Response<Ok<GetByIdPermissionResponse>>(200, "Permiso encontrado exitosamente");
                s.Response<NotFound<string>>(404, "El permiso no fue encontrado");
            });
        }

        public override async Task<Results<Ok<GetByIdPermissionResponse>, NotFound<string>>> 
            ExecuteAsync(GetByIdPermissionRequest req, CancellationToken ct)
        {
            // Buscar el permiso por ID incluyendo roles
            var permission = await dbContext.Persmisions
                .Include(p => p.RolePermissions)
                    .ThenInclude(rp => rp.Role)
                .FirstOrDefaultAsync(p => p.Id == req.PermissionId, ct);
                
            if (permission == null)
            {
                return TypedResults.NotFound("Permiso no encontrado");
            }

            var response = new GetByIdPermissionResponse
            {
                Id = permission.Id,
                Name = permission.Name,
                Description = permission.Description,
                Resource = permission.Resource,
                Type = permission.Type.ToString(),
                DisplayName = permission.DisplayName,
                RolesCount = permission.RolePermissions.Count,
                Roles = permission.RolePermissions.Select(rp => new RoleDto
                {
                    Id = rp.Role.Id,
                    Name = rp.Role.Name,
                    Description = rp.Role.Description,
                    IsActive = rp.Role.IsActive,
                    AssignedAt = rp.AssignedAt
                }).ToList()
            };

            return TypedResults.Ok(response);
        }
    }
}
