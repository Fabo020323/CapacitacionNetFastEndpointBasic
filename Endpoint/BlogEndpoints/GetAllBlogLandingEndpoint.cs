using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.BlogEndpoints.BlogRequest;
using Suntravel.Endpoint.BlogEndpoints.BlogResponse;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Extensions;

namespace Suntravel.Endpoint.BlogEndpoints
{
    public class GetAllBlogLandingEndpoint(SuntravelDbContext dbContext) :
        Endpoint<GetAllBlogRequest, Results<Ok<PaginatedResponse<GetAllBlogResponse>>, ProblemDetails>>
    {
        public override void Configure()
        {
            Get("/blog/all_blogs_landing");
            AllowAnonymous();
            Description(x => x
                .WithName("GetAllBlogsLanding")
                .WithSummary("Gets all blogs for landing page without authentication")
                .Produces<PaginatedResponse<GetAllBlogResponse>>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError));
        }

        public override async Task<Results<Ok<PaginatedResponse<GetAllBlogResponse>>, ProblemDetails>>
        ExecuteAsync(
            GetAllBlogRequest request,
            CancellationToken ct)
        {
            var blogs = dbContext.Blogs
                .Include(b => b.BlogTranslates)
                    .ThenInclude(bt => bt.Language)
                .AsNoTracking();


            if (!string.IsNullOrEmpty(request.Search))
            {
                var search = request.Search.ToLower();
                blogs = blogs.Where(b => b.BlogTranslates!.Any(bt =>
                    bt.Name.ToLower().Contains(search) ||
                    bt.HTMlContent.ToLower().Contains(search)
                ));
            }

            if (!string.IsNullOrEmpty(request.Language))
            {
                var lang = request.Language.ToLower();
                blogs = blogs.Where(b => b.BlogTranslates!.Any(bt => bt.Language.Code.ToLower() == lang));
            }

            // Filter by BlogType if provided
            if (request.BlogType.HasValue)
            {
                blogs = blogs.Where(b => b.blogType == request.BlogType.Value);
            }

            // Filter by Top if provided
            if (request.Top.HasValue)
            {
                blogs = blogs.Where(b => b.Top == request.Top.Value);
            }
            blogs = blogs.Where(b => b.IsActive);
            var blogList = (await blogs.ToListAsync(ct)).AsEnumerable();

            var totalCount = blogList.Count();
            var page = request.Page ?? 1;
            var pageSize = request.PageSize ?? 10;

            blogList = blogList
                .OrderByProperty(request.SortBy!, request.IsDescending ?? false)
                .PaginatePage(page, pageSize);

            var responseData = blogList.Select(b => new GetAllBlogResponse
            {
                Id = b.Id,
                PrincipalName = b.PrincipalName,
                PrincipalImage = b.PrincipalImage,
                Images = b.Images ?? new List<string>(),
                IsActive = b.IsActive,
                BlogType = b.blogType,
                Top = b.Top,
                BlogDestinations = b.BlogDestinations?
                    .Select(bd => new BlogDestinationsResponse
                    {
                        Id = bd.IdDestination,

                    }).ToList() ?? new List<BlogDestinationsResponse>(),
                
                BlogServices = b.BlogServices?
                    .Select(bs => new BlogServicesResponse
                    {
                        Id = bs.IdService,
                    }).ToList() ?? new List<BlogServicesResponse>(),
                
                BlogTranslates = b.BlogTranslates?
                    .Select(bt => new BlogTranslateResponse
                    {
                        IdTranslate = bt.Id,
                        IdBlog = bt.IdBlog,
                        LanguageCode = bt.Language.Code,
                        Name = bt.Name,
                        HTMlContent = bt.HTMlContent
                    }).ToList() ?? new List<BlogTranslateResponse>()
            });

            return TypedResults.Ok(new PaginatedResponse<GetAllBlogResponse>
            {
                Data = responseData,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            });
        }
    }
}
