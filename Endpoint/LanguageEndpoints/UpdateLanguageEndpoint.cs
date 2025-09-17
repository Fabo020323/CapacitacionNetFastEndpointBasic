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
    [RequirePermission("UpdateLanguagePermission", "languages", PermissionType.Edit,
                  Description = "Actualizar idiomas existentes")]
    public class UpdateLanguageEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<UpdateLanguageRequest, Results<Ok<UpdateLanguageResponse>, NotFound<string>, Conflict<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("/language/update/{id}");
            Description(x => x
                .WithName("UpdateLanguage")
                .WithSummary("Updates an existing language")
                .Produces<UpdateLanguageResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .ProducesProblem(StatusCodes.Status401Unauthorized));
        }

        public override async Task<Results<Ok<UpdateLanguageResponse>, NotFound<string>, Conflict<string>, ProblemDetails, UnauthorizedHttpResult>>
            ExecuteAsync(UpdateLanguageRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "UpdateLanguagePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Buscar el idioma por ID
            var language = await dbContext.Languages
                .FirstOrDefaultAsync(l => l.Id == req.Id, ct);

            if (language == null)
            {
                return TypedResults.NotFound($"Language with ID {req.Id} not found");
            }

            // Verificar si el código ya existe en otro idioma
            if (!string.IsNullOrEmpty(req.Code) && req.Code.ToLower() != language.Code.ToLower())
            {
                var existingLanguage = await dbContext.Languages
                    .FirstOrDefaultAsync(l => l.Code.ToLower() == req.Code.ToLower() && l.Id != req.Id, ct);

                if (existingLanguage != null)
                {
                    return TypedResults.Conflict($"Language with code '{req.Code}' already exists");
                }
            }

            // Actualizar campos
            if (!string.IsNullOrEmpty(req.Code))
                language.Code = req.Code.Trim();
            
            if (!string.IsNullOrEmpty(req.Name))
                language.Name = req.Name.Trim();
            
            language.IsActive = req.IsActive;

            await dbContext.SaveChangesAsync(ct);

            var response = new UpdateLanguageResponse
            {
                Id = language.Id,
                Code = language.Code,
                Name = language.Name,
                IsActive = language.IsActive,
                Message = "Language updated successfully"
            };

            return TypedResults.Ok(response);
        }
    }
}
