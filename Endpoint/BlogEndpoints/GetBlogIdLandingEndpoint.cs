using FastEndpoints;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Utils.Authorization;
using Suntravel.Data;
using Suntravel.Endpoint.BlogEndpoints.BlogRequest;
using Suntravel.Endpoint.BlogEndpoints.BlogResponse;
namespace Suntravel.Endpoint.BlogEndpoints
{
    public class GetBlogByIdLandingEndpoint(SuntravelDbContext dbContext) :
        Endpoint<GetBlogByIdRequest, Results<Ok<GetBlogByIdResponse>, NotFound<string>, ProblemDetails>>
    {
        public override void Configure()
        {
            Get("/blog/{Id}/get_by_id_landing");
            AllowAnonymous();
            Description(x => x
                .WithName("GetBlogByIdLanding")
                .WithSummary("Gets a blog by ID with translations and associated destinations and services in the requested language")
                .Produces<GetBlogByIdResponse>()
                .ProducesProblem(404)
                .Produces<string>(StatusCodes.Status404NotFound));
        }

        public override async Task<Results<Ok<GetBlogByIdResponse>, NotFound<string>, ProblemDetails>>
            ExecuteAsync(GetBlogByIdRequest req, CancellationToken ct)
        {
            
            var languageCode = string.IsNullOrWhiteSpace(req.LanguageCode) ? "es" : req.LanguageCode.Trim().ToLower();

            var blog = await dbContext.Blogs
                .Include(b => b.BlogTranslates)
                .ThenInclude(bt => bt.Language)
                .Include(b => b.BlogDestinations)
                    .ThenInclude(bd => bd.Destination)
                        .ThenInclude(d => d.DestinationTranslates)
                .Include(b => b.BlogServices)
                    .ThenInclude(bs => bs.Service)
                        .ThenInclude(s => s.ServiceTranslates)
                .FirstOrDefaultAsync(b => b.Id == req.Id, ct);

            if (blog == null)
            {
                return TypedResults.NotFound($"Blog with ID {req.Id} not found.");
            }

            if (!blog.IsActive)
            {
                return TypedResults.NotFound($"Blog with ID {req.Id} is not active.");
            }

             var blogTranslate = blog.BlogTranslates?
                .Where(bt => bt.Language != null)
                .FirstOrDefault(bt => bt.Language.Code.Equals(languageCode, StringComparison.OrdinalIgnoreCase))
                ?? blog.BlogTranslates?
                    .Where(bt => bt.Language != null)
                    .FirstOrDefault(bt => bt.Language.Code.Equals("es", StringComparison.OrdinalIgnoreCase));

            if (blogTranslate == null)
            {
                return TypedResults.NotFound($"No translation available for blog ID {req.Id} in language '{languageCode}' or fallback 'es'.");
            }

            var destinations = blog.BlogDestinations?
                .Where(bd => bd.Destination != null && bd.Destination.IsActive)
                .Select(bd =>
                {
                    var destTranslate = bd.Destination!.DestinationTranslates?
                        .Where(bt => bt.Language != null)
                        .FirstOrDefault(dt => dt.Language.Code.Equals(languageCode, StringComparison.OrdinalIgnoreCase))
                        ?? bd.Destination.DestinationTranslates?
                            .Where(bt => bt.Language != null)
                            .FirstOrDefault(dt => dt.Language.Code.Equals("es", StringComparison.OrdinalIgnoreCase));

                    return new DestinationSummaryResponse
                    {
                        Id = bd.IdDestination,
                        Name = destTranslate?.Name ?? "Unnamed Destination",
                        PrincipalImage = blog?.PrincipalImage ?? bd.Destination.PrincipalImage
                    };
                })
                .ToList() ?? new List<DestinationSummaryResponse>();

            var services = blog.BlogServices?
                .Where(bs => bs.Service != null && bs.Service.IsActive)
                .Select(bs =>
                {
                    var serviceTranslate = bs.Service!.ServiceTranslates?
                        .Where(bt => bt.Language != null)
                        .FirstOrDefault(st => st.Language.Code.Equals(languageCode, StringComparison.OrdinalIgnoreCase))
                        ?? bs.Service.ServiceTranslates?
                            .Where(bt => bt.Language != null)
                            .FirstOrDefault(st => st.Language.Code.Equals("es", StringComparison.OrdinalIgnoreCase));

                    return new ServiceSummaryResponse
                    {
                        Id = bs.IdService,
                        Name = serviceTranslate?.Name ?? "Unnamed Service",
                    };
                })
                .ToList() ?? new List<ServiceSummaryResponse>();

            var response = new GetBlogByIdResponse
            {
                Id = blog.Id,
                PrincipalName = blog.PrincipalName,
                PrincipalImage = blog.PrincipalImage,
                IsActive = blog.IsActive,
                BlogType = blog.blogType,
                Top = blog.Top,
                BlogTranslates = blog.BlogTranslates.Select(bt => new BlogTranslateResponse
                {
                    Name = bt.Name,
                    HTMlContent = bt.HTMlContent,
                    IdBlog = bt.IdBlog,
                    IdTranslate = bt.Id,
                    LanguageCode = bt.Language.Code
                }).ToList() ?? new List<BlogTranslateResponse>(),
                Destinations = destinations,
                Services = services
            };

            return TypedResults.Ok(response);
        }
    }
}
