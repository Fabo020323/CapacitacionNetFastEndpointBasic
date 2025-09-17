using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
using Suntravel.Endpoint.LanguageEndpoints.LanguageRequest;
using Suntravel.Endpoint.LanguageEndpoints.LanguageResponse;
using Suntravel.Utils.Authorization;

namespace Suntravel.Endpoint.LanguageEndpoints
{
    [RequirePermission("ViewDetailsLanguagePermission", "languages", PermissionType.ViewDetails,
                  Description = "Ver detalles de un idioma específico")]
    public class GetLanguageByIdEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<GetLanguageByIdRequest, Results<Ok<GetLanguageByIdResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("/language/getById/{id}");
            Description(x => x
                .WithName("GetLanguageById")
                .WithSummary("Gets a language by its ID")
                .Produces<GetLanguageByIdResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .ProducesProblem(StatusCodes.Status401Unauthorized));
        }

        public override async Task<Results<Ok<GetLanguageByIdResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
            ExecuteAsync(GetLanguageByIdRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "ViewDetailsLanguagePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Buscar el idioma por ID
            var language = await dbContext.Languages
                .Where(l => l.Id == req.Id)
                .Select(l => new GetLanguageByIdResponse
                {
                    Id = l.Id,
                    Code = l.Code,
                    Name = l.Name,
                    IsActive = l.IsActive
                })
                .FirstOrDefaultAsync(ct);

            if (language == null)
            {
                return TypedResults.NotFound($"Language with ID {req.Id} not found");
            }

            var response = new GetLanguageByIdResponse
            {
                Id = language.Id,
                Code = language.Code,
                Name = language.Name,
                IsActive = language.IsActive
            };

            return TypedResults.Ok(response);
        }
    }
}
