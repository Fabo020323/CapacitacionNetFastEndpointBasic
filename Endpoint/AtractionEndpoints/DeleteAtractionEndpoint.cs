using FastEndpoints;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

using Suntravel.Data;
using Suntravel.Endpoint.AtractionEndpoints.AtractionRequest;
using Suntravel.Services.MinioService;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.AtractionEndpoints
{
    [RequirePermission("DeleteAttractionPermission", "attractions", PermissionType.Delete, 
                  Description = "Eliminar atracciones")]
    public class DeleteAtractionEndpoint(SuntravelDbContext dbContext, IBlobServices blobServices, PermissionChecker permissionChecker) :
        Endpoint<DeleteAtractionRequest, Results<Ok<string>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Delete("/atraction/{IdDeleteAtraction}/delete");
            Description(x => x
                .WithName("DeleteAtraction")
                .WithSummary("Deletes an attraction by ID (soft delete)")
                .Produces<StringResponse>()
                .ProducesProblemDetails()
                .Produces<string>(StatusCodes.Status404NotFound));
        }

        public override async Task<Results<Ok<string>, NotFound<string>, ProblemDetails,UnauthorizedHttpResult>>
            ExecuteAsync(DeleteAtractionRequest request, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "DeleteAttractionPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            var atraction = await dbContext.Atractions
                .SingleOrDefaultAsync(s => s.Id == request.IdDeleteAtraction, ct);
            
            if (atraction is null)
                return TypedResults.NotFound($"Atraction with ID {request.IdDeleteAtraction} not found.");
            

            dbContext.Atractions.Remove(atraction);
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok($"Atraction with id {atraction.Id} deleted successfully.");
        }
    }
}
