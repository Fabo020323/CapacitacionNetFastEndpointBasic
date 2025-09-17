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
    [RequirePermission("AsignRolToUserPermission", "Roles", PermissionType.Edit)]
    public class AsignRolToUserEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
     Endpoint<AsignRolToUserRequest, Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        
        public override void Configure()
        {
            Post("roles/asign-role-to-user");
            Summary(s =>
            {
                s.Summary = "Asign a role to a user";
                s.Description = "Asign a role to a user";
                s.Response<Ok<StringResponse>>(200, "The role was assigned to the user");
                s.Response<NotFound<string>>(404, "The user or role was not found");
                s.Response<BadRequest<string>>(400, "The request is invalid");
            });
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
         ExecuteAsync(AsignRolToUserRequest req, CancellationToken ct)
        {
             var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "AsignRolToUserPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            var user = await dbContext.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == req.UserId, ct);
            if (user == null)
            {
                return TypedResults.NotFound("User not found");
            }

            var role = await dbContext.Roles.FindAsync(req.RoleId);

            if (role == null)
            {
                return TypedResults.NotFound("Role not found");
            }

            var existingUserRole = user.UserRoles.FirstOrDefault(ur => ur.RoleId == req.RoleId);

            if (existingUserRole != null)
            {
                return TypedResults.BadRequest("User already has this role");
            }

            var userRole = new UserRole
            {
                UserId = req.UserId,
                RoleId = req.RoleId,
                AssignedAt = DateTime.UtcNow
            };

            dbContext.UserRoles.Add(userRole);
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new StringResponse
            {
                Response = "Role assigned successfully"
            });
        }
    }
}