using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models;
using Suntravel.Data.Models.Users;
using Suntravel.Endpoint.LanguageEndpoints.LanguageRequest;
using Suntravel.Endpoint.LanguageEndpoints.LanguageResponse;
using Suntravel.Utils.Authorization;

namespace Suntravel.Endpoint.LanguageEndpoints
{
    [RequirePermission("CreateLanguagePermission", "languages", PermissionType.Create,
                  Description = "Crear nuevos idiomas")]
    public class CreateLanguageEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<CreateLanguageRequest, Results<Ok<CreateLanguageResponse>, Conflict<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("/language/create");
            Description(x => x
                .WithName("CreateLanguage")
                .WithSummary("Creates a new language")
                .Produces<CreateLanguageResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .ProducesProblem(StatusCodes.Status401Unauthorized));
        }

        public override async Task<Results<Ok<CreateLanguageResponse>, Conflict<string>, ProblemDetails, UnauthorizedHttpResult>>
            ExecuteAsync(CreateLanguageRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "CreateLanguagePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Verificar si ya existe un idioma con el mismo código
            var existingLanguage = await dbContext.Languages
                .FirstOrDefaultAsync(l => l.Code.ToLower() == req.Code.ToLower(), ct);

            if (existingLanguage != null)
            {
                return TypedResults.Conflict($"Language with code '{req.Code}' already exists");
            }

            // Crear nuevo idioma
            var language = new Language
            {
                Code = req.Code.Trim(),
                Name = req.Name.Trim(),
                IsActive = req.IsActive
            };

            dbContext.Languages.Add(language);
            await dbContext.SaveChangesAsync(ct);

            var response = new CreateLanguageResponse
            {
                Id = language.Id,
                Code = language.Code,
                Name = language.Name,
                IsActive = language.IsActive,
                Message = "Language created successfully"
            };

            return TypedResults.Ok(response);
        }
    }
}
