using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesRequest;
using Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesResponse;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Extensions;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint
{
    [RequirePermission("ViewAllRolesPermission", "Roles", PermissionType.ViewAll)]
    public class GetAllRolesEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<GetAllRolesRequest, Results<Ok<PaginatedResponse<GetAllRolesResponse>>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("/roles/all_roles");
            Description(x => x
                .WithName("GetAllRoles")
                .Produces<PaginatedResponse<GetAllRolesResponse>>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .Produces<UnauthorizedHttpResult>(StatusCodes.Status401Unauthorized));
        }

        public override async Task<Results<Ok<PaginatedResponse<GetAllRolesResponse>>, ProblemDetails, UnauthorizedHttpResult>> ExecuteAsync(
            GetAllRolesRequest request,
            CancellationToken ct)
        {
            // Autorización
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "ViewAllRolesPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            var roles = dbContext.Roles
                .Include(r => r.UserRoles)
                .Include(r => r.RolePermissions)
                .AsNoTracking();

            if (!string.IsNullOrEmpty(request.Search))
            {
                var search = request.Search.ToLower();
                roles = roles.Where(r => r.Name.ToLower().Contains(search)
                || (r.Description != null && r.Description.ToLower().Contains(search)));
            }

            roles = roles
                .Where(r => request.Name == null || r.Name.ToLower().Contains(request.Name.ToLower()))
                .Where(r => request.Description == null || (r.Description != null && r.Description.ToLower().Contains(request.Description.ToLower())))
                .Where(r => request.IsActive == null || r.IsActive == request.IsActive)
                .Where(r => request.CreatedTo == null || r.CreatedAt <= request.CreatedTo);

            var rolesList = (await roles.ToListAsync(ct)).AsEnumerable();

            var totalCount = rolesList.Count();
            var page = request.Page ?? 1;
            var pageSize = request.PageSize ?? 10;

            rolesList = rolesList
                .OrderByProperty(request.SortBy ?? "Name", request.IsDescending ?? false)
                .PaginatePage(page, pageSize);

            var responseData = rolesList.Select(r => new GetAllRolesResponse
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                CreatedAt = r.CreatedAt,
                IsActive = r.IsActive,
                UsersCount = r.UserRoles.Count,
                PermissionsCount = r.RolePermissions.Count
            });

            return TypedResults.Ok(new PaginatedResponse<GetAllRolesResponse>
            {
                Data = responseData,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            });
        }
    }
}
