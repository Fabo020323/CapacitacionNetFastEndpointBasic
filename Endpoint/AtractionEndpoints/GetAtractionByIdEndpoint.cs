using FastEndpoints;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Utils.Authorization;
using Suntravel.Data;
using Suntravel.Endpoint.AtractionEndpoints.AtractionRequest;
using Suntravel.Endpoint.AtractionEndpoints.AtractionResponse;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.AtractionEndpoints
{
    [RequirePermission("ViewDetailsAttractionPermission", "attractions", PermissionType.ViewDetails, 
                  Description = "Ver detalles de atracciones")]
    public class GetAtractionByIdEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<GetAtractionByIdRequest, Results<Ok<GetAtractionByIdResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("/atraction/{IdAtraction}/get_by_id");
            Description(x => x
                .WithName("GetAtractionById")
                .WithSummary("Gets an attraction by ID with translation in the requested language")
                .Produces<GetAtractionByIdResponse>()
                .ProducesProblem(404)
                .Produces<string>(StatusCodes.Status404NotFound));
        }

        public override async Task<Results<Ok<GetAtractionByIdResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
            ExecuteAsync(GetAtractionByIdRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "ViewDetailsAttractionPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            var languageCode = string.IsNullOrWhiteSpace(req.LanguageCode)
                ? "es"
                : req.LanguageCode.Trim().ToLower();

            var atraction = await dbContext.Atractions
                .Include(a => a.AtractionTranslates)
                    .ThenInclude(at => at.Language)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == req.IdAtraction, ct);

            if (atraction == null)
            {
                return TypedResults.NotFound($"Atraction with ID {req.IdAtraction} not found.");
            }

            var translate = atraction.AtractionTranslates?
                .FirstOrDefault(at => at.Language.Code == languageCode);

            if (translate == null)
            {
                return TypedResults.NotFound(
                    $"No translation available for attraction ID {req.IdAtraction} in language '{languageCode}' or fallback 'es'.");
            }

            var response = new GetAtractionByIdResponse
            {
                PrincipalName = atraction.PrincipalName,
                Id = atraction.Id,
                Image = atraction.Image,
                Images = atraction.Images,
                IsActive = atraction.IsActive,
                Translates = atraction.AtractionTranslates.Select(at =>
                    new AtractionTranslateByIdResponse
                    {
                        AtractionTranslateId = at.Id,
                        Name = at.Name,
                        Code = at.Language.Code,
                        Description = at.Description,
                        Duration = at.Duration,
                        IncludedAtractions = at.IncludedAtractions,
                        MinPrice = at.MinPrice
                    }
                ).ToList() ?? new List<AtractionTranslateByIdResponse>() 
            };

            return TypedResults.Ok(response);
        }
    }
}
