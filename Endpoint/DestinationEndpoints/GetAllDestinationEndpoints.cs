using FastEndpoints;
using Suntravel.Endpoint.DestinationEndpoints.DestinationRequest;
using Suntravel.Endpoint.DestinationEndpoints.DestinationResponse;
using Suntravel.Utils.Authorization;
using Suntravel.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Utils.Extensions;
using Suntravel.Utils.Commons;
using Suntravel.Data.Models.Users;
using Suntravel.Data.Attributes;
namespace Suntravel.Endpoint.DestinationEndpoints
{
    [RequirePermission("GetAllDestinationPermission", "destinations", PermissionType.ViewAll, 
                  Description = "Obtener todos los destinos")]
    public class GetAllDestinationEndpoints(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<GetAllDestinationRequest, Results<Ok<PaginatedResponse<GetAllDestinationsResponse>>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("/destination/all");
            Description(x => x
                .WithName("GetAllDestination")
                .Produces<PaginatedResponse<GetAllDestinationsResponse>>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError));
        }
        public override async Task<Results<Ok<PaginatedResponse<GetAllDestinationsResponse>>, ProblemDetails, UnauthorizedHttpResult>>
        ExecuteAsync(GetAllDestinationRequest request, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "GetAllDestinationPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            //Query Sql
            var destinations = dbContext.Destinations
                .Include(d => d.DestinationTranslates)
                .ThenInclude(dt => dt.Language)  
                .AsNoTracking();
            //basic filters
            if (!string.IsNullOrEmpty(request.Search))
            {
                var search = request.Search.ToLower();
                destinations = destinations.Where(d => d.DestinationTranslates.Any(dt => dt.Name.ToLower().Contains(search)));
            }

            //filter by language
            if (!string.IsNullOrEmpty(request.Language))
            {
                destinations = destinations.Where(d => d.DestinationTranslates == null  ||
                d.DestinationTranslates.Any(dt => dt.Language.Code.ToLower().Contains(request.Language)));
            }



            // Enumerable var ord = (await orders.ToListAsync(ct)).AsEnumerable();
            var dest = (await destinations.ToListAsync(ct)).AsEnumerable();

            //filter by order
            var totalCount = dest.Count();
            var page = request?.Page ?? 1;
            var pageSize = request?.PageSize ?? 10;
            dest = dest.OrderByProperty(request.SortBy!, request.IsDescending ?? false)
                .PaginatePage(page, pageSize);

            //map to response
            var responseData = dest.Select(d => new GetAllDestinationsResponse
            {
                IdDestination = d.Id,
                PrincipalImage = d.PrincipalImage,
                PrincipalName = d.PrincipalName,
                Images = d.Images,
                IsActive = d.IsActive,
                DestinationTraslateResponses = d.DestinationTranslates
                    .Select(dt => new DestinationTraslateResponse
                    {
                        Id = dt.Id,
                        LanguageCode = dt.Language.Code,
                        Name = dt.Name,
                        Description = dt.Description,
                        Curiosities = dt.Curiosities
                    }).ToList()

            });
            return TypedResults.Ok(new PaginatedResponse<GetAllDestinationsResponse>
            {
                Data = responseData,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            });


        }
    }
}
