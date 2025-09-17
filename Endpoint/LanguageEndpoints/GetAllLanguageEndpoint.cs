using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
using Suntravel.Endpoint.LanguageEndpoints.LanguageRequest;
using Suntravel.Endpoint.LanguageEndpoints.LanguageResponse;
using Suntravel.Utils.Authorization;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Extensions;

namespace Suntravel.Endpoint.LanguageEndpoints
{
    [RequirePermission("ViewAllLanguagePermission", "languages", PermissionType.ViewAll,
                  Description = "Ver todos los idiomas")]
    public class GetAllLanguageEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<GetAllLanguageRequest, Results<Ok<PaginatedResponse<GetAllLanguageResponse>>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("/language/getAll");
            Description(x => x
                .WithName("GetAllLanguages")
                .WithSummary("Gets all languages with pagination")
                .Produces<PaginatedResponse<GetAllLanguageResponse>>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .ProducesProblem(StatusCodes.Status401Unauthorized));
        }

        public override async Task<Results<Ok<PaginatedResponse<GetAllLanguageResponse>>, ProblemDetails, UnauthorizedHttpResult>>
            ExecuteAsync(GetAllLanguageRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "ViewAllLanguagePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            var languages = dbContext.Languages.AsNoTracking();

            // Aplicar filtros si se proporcionan
            if (!string.IsNullOrEmpty(req.Search))
            {
                var search = req.Search.ToLower();
                languages = languages.Where(l => l.Code.ToLower().Contains(search) || 
                                                l.Name.ToLower().Contains(search));
            }

            if (req.IsActive.HasValue)
            {
                languages = languages.Where(l => l.IsActive == req.IsActive.Value);
            }

            var languageList = (await languages.ToListAsync(ct)).AsEnumerable();

            var totalCount = languageList.Count();
            var page = req.Page ?? 1;
            var pageSize = req.PageSize ?? 10;

            languageList = languageList
                .OrderByProperty(req.SortBy!, req.IsDescending ?? false)
                .PaginatePage(page, pageSize);

            var responseData = languageList.Select(l => new GetAllLanguageResponse
            {
                Id = l.Id,
                Code = l.Code,
                Name = l.Name,
                IsActive = l.IsActive
            });

            return TypedResults.Ok(new PaginatedResponse<GetAllLanguageResponse>
            {
                Data = responseData,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }
    }
}
