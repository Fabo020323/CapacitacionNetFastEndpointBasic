using FastEndpoints;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Models;
using Suntravel.Endpoint.BlogEndpoints.BlogResponse;
using Suntravel.Endpoint.ServiceEnpoints.ServiceRequest;
using Suntravel.Endpoint.ServiceEnpoints.ServiceResponse;
using Suntravel.Utils.Authorization;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Extensions;

namespace Suntravel.Endpoint.ServiceEnpoints
{
    public class GetAllServicesLandingEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<GetAllServicesRequest, Results<Ok<PaginatedResponse<GetAllServiceResponse>>, NotFound<string>,ProblemHttpResult, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("/service/all_services_landing");
            AllowAnonymous();
            Description(x => x
                .WithName("GetAllServiceLanding")
                .Produces<PaginatedResponse<GetAllServiceResponse>>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError));
        }

        public override async Task<Results<Ok<PaginatedResponse<GetAllServiceResponse>>, NotFound<string>, ProblemHttpResult, UnauthorizedHttpResult>>
            ExecuteAsync(GetAllServicesRequest request, CancellationToken ct)
        {
            //Query Sql
            var services = dbContext.Services
                .Include(s => s.ServiceTranslates)
                    .ThenInclude(s => s.Language)
                .Include(service => service.BlogServices!)
                        .ThenInclude(blog => blog.Blog)
                            .ThenInclude(blogTranslate => blogTranslate.BlogTranslates!)
                                .ThenInclude(bt => bt.Language)
                .Where(s => s.IsActive)
                .AsNoTracking();

            //basic filters
            if (!string.IsNullOrEmpty(request.Search))
            {
                var search = request.Search.ToLower();
                services = services.Where(s => s.PrincipalName.ToLower().Contains(search));
            }
            if (!string.IsNullOrEmpty(request.Language))
            {
                var language = request.Language.ToLower();
                services = services.Where(a => a.ServiceTranslates != null && a.ServiceTranslates.Any(at => at.Language.Code.ToLower() == language));
            }


            // Enumerable var ord = (await orders.ToListAsync(ct)).AsEnumerable();
            var serv = (await services.ToListAsync(ct)).AsEnumerable();

            //filter by order
            var totalCount = serv.Count();
            var page = request?.Page ?? 1;
            var pageSize = request?.PageSize ?? 10;

            serv = serv.OrderByProperty(request.SortBy ?? "Id", request.IsDescending ?? false)
                .PaginatePage(page, pageSize);

            //Response Data
            var responseData = serv.Select(s => new GetAllServiceResponse
            {
                Id = s.Id,
                Images = s.Images,
                IsActive = s.IsActive,
                PrincipalImage = s.PrincipalImage,
                PrincipalName = s.PrincipalName,
                IncludedServices = s.IncludedServices,
                BlogServices = s.BlogServices?.Select(bs =>
                {
                    var blogTranslate = bs.Blog.BlogTranslates?
                        .FirstOrDefault(bt => bt.Language.Code == request.Language);

                    return new BlogResponse
                    {
                        IdBlog = bs.Blog.Id,
                        Blog = bs.Blog,
                        LanguageCode = blogTranslate?.Language.Code ?? "es",
                        PrincipalImage = bs.Blog.PrincipalImage,
                        Images = bs.Blog.Images,
                        IsActive = bs.Blog.IsActive,
                        IdTranslate = blogTranslate?.Id ?? 0,
                        BlogType = bs.Blog.blogType,
                        Top = bs.Blog.Top
                    };
                })
                .Where(br => br.LanguageCode == request.Language)
                .ToList() ?? new List<BlogResponse>(),
                
                ServiceTranslates = s.ServiceTranslates?.Select(st => new ServiceTranslateResponse
                {
                    IdTranslate = st.Id,
                    IdService = st.IdService,
                    LanguageCode = st.Language.Code,
                    Name = st.Name,
                    Description = st.Description,
                    IncludedServices = st.IncludedServices
                }).ToList() ?? new List<ServiceTranslateResponse>()
            });

            //Return Response
            return TypedResults.Ok(new PaginatedResponse<GetAllServiceResponse>
            {
                Data = responseData,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }
    }
}
