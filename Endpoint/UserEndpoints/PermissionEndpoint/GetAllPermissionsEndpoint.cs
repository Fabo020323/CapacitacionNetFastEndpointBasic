using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.UserEndpoints.PermissionEndpoint.PermissionRequest;
using Suntravel.Endpoint.UserEndpoints.PermissionEndpoint.PermissionResponse;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Extensions;

namespace Suntravel.Endpoint.UserEndpoints.PermissionEndpoint
{
    public class GetAllPermissionsEndpoint(SuntravelDbContext dbContext) :
        Endpoint<GetAllPermissionsRequest, Results<Ok<PaginatedResponse<GetAllPermissionsResponse>>, ProblemDetails>>
    {
        public override void Configure()
        {
            Get("/permissions/all_permissions");
            AllowAnonymous();
            Description(x => x
                .WithName("GetAllPermissions")
                .Produces<PaginatedResponse<GetAllPermissionsResponse>>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError));
        }

        public override async Task<Results<Ok<PaginatedResponse<GetAllPermissionsResponse>>, ProblemDetails>> ExecuteAsync(
            GetAllPermissionsRequest request,
            CancellationToken ct)
        {
            var permissions = dbContext.Persmisions
                .Include(p => p.RolePermissions)
                .AsNoTracking();

            if (!string.IsNullOrEmpty(request.Search))
            {
                var search = request.Search.ToLower();
                permissions = permissions.Where(p => p.Name.ToLower().Contains(search)
                    || (p.Description != null && p.Description.ToLower().Contains(search))
                    || p.Resource.ToLower().Contains(search));
            }

            permissions = permissions
                .Where(p => request.Name == null || p.Name.ToLower().Contains(request.Name.ToLower()))
                .Where(p => request.Description == null || (p.Description != null && p.Description.ToLower().Contains(request.Description.ToLower())))
                .Where(p => request.Resource == null || p.Resource.ToLower().Contains(request.Resource.ToLower()))
                .Where(p => request.Type == null || p.Type == request.Type);

            var permissionsList = (await permissions.ToListAsync(ct)).AsEnumerable();

            var totalCount = permissionsList.Count();
            var page = request.Page ?? 1;
            var pageSize = request.PageSize ?? 10;

            permissionsList = permissionsList
                .OrderByProperty(request.SortBy ?? "Name", request.IsDescending ?? false)
                .PaginatePage(page, pageSize);

            var responseData = permissionsList.Select(p => new GetAllPermissionsResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Resource = p.Resource,
                Type = p.Type.ToString(),
                RolesCount = p.RolePermissions.Count,
                DisplayName = p.DisplayName
            });

            return TypedResults.Ok(new PaginatedResponse<GetAllPermissionsResponse>
            {
                Data = responseData,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            });
        }
    }
}
