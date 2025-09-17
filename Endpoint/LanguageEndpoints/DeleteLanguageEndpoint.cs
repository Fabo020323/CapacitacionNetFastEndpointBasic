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
    [RequirePermission("DeleteLanguagePermission", "languages", PermissionType.Delete,
                  Description = "Eliminar idiomas")]
    public class DeleteLanguageEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<DeleteLanguageRequest, Results<Ok<DeleteLanguageResponse>, NotFound<string>, Conflict<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Delete("/language/delete/{id}");
            Description(x => x
                .WithName("DeleteLanguage")
                .WithSummary("Deletes an existing language")
                .Produces<DeleteLanguageResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .ProducesProblem(StatusCodes.Status401Unauthorized));
        }

        public override async Task<Results<Ok<DeleteLanguageResponse>, NotFound<string>, Conflict<string>, ProblemDetails, UnauthorizedHttpResult>>
            ExecuteAsync(DeleteLanguageRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "DeleteLanguagePermission");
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

            // Verificar si el idioma está siendo usado en otras entidades
            var isLanguageUsed = await dbContext.BlogTranslates.AnyAsync(bt => bt.LanguageId == req.Id, ct) ||
                                 await dbContext.ServiceTranslates.AnyAsync(st => st.LanguageId == req.Id, ct) ||
                                 await dbContext.DestinationTranslates.AnyAsync(dt => dt.LanguageId == req.Id, ct) ||
                                 await dbContext.AtractionTranslates.AnyAsync(at => at.LanguageId == req.Id, ct);

            if (isLanguageUsed)
            {
                return TypedResults.Conflict("Cannot delete language because it is being used by other entities. Consider deactivating it instead.");
            }

            // Eliminar el idioma
            dbContext.Languages.Remove(language);
            await dbContext.SaveChangesAsync(ct);

            var response = new DeleteLanguageResponse
            {
                Id = req.Id,
                Message = "Language deleted successfully"
            };

            return TypedResults.Ok(response);
        }
    }
}
