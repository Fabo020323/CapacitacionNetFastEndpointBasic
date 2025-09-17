using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
using Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesRequest;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Authorization;
namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint
{
    [RequirePermission("DeleteRolToUserPermission", "Roles", PermissionType.Delete)]
    public class DeleteRolToUserEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
     Endpoint<DeleteRolToUserRequest, Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Delete("roles/remove-role-from-user");
            Summary(s =>
            {
                s.Summary = "Remove a role from a user";
                s.Description = "Remove a role assignment from a user";
                s.Response<Ok<StringResponse>>(200, "The role was removed from the user");
                s.Response<NotFound<string>>(404, "The user, role or assignment was not found");
                s.Response<BadRequest<string>>(400, "The request is invalid");
            });
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>,UnauthorizedHttpResult>> 
            ExecuteAsync(DeleteRolToUserRequest req, CancellationToken ct)
        {
             var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "DeleteRolToUserPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            // Verificar si el usuario existe
            var user = await dbContext.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.Id == req.UserId, ct);
                
            if (user == null)
            {
                return TypedResults.NotFound("User not found");
            }

            // Verificar si el rol existe
            var role = await dbContext.Roles.FindAsync(req.RoleId);
            if (role == null)
            {
                return TypedResults.NotFound("Role not found");
            }

            // Buscar la asignación del rol al usuario
            var userRole = user.UserRoles
                .FirstOrDefault(ur => ur.RoleId == req.RoleId);

            if (userRole == null)
            {
                return TypedResults.NotFound("User does not have this role assigned");
            }

            // Remover la asignación del rol
            dbContext.UserRoles.Remove(userRole);
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new StringResponse
            {
                Response = "Role removed from user successfully"
            });
        }
    }
}
