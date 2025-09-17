using FastEndpoints;

using Microsoft.AspNetCore.Http.HttpResults;

using Suntravel.Data;
using Suntravel.Data.Models;
using Suntravel.Endpoint.DestinationEndpoints.DestinationRequest;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Models.Users;
using Suntravel.Data.Attributes;
using Microsoft.EntityFrameworkCore;
namespace Suntravel.Endpoint.DestinationEndpoints
{
    [RequirePermission("DeleteDestinationPermission", "destinations", PermissionType.Delete, 
                  Description = "Eliminar destinos")]
    public class DeleteDestinationEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<DeleteDestinationRequest, Results<Ok<StringResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Delete("/destination/{IdDeleteDestination}/delete");
            Description(b => b
                .WithTags("Destination")
                .Produces<StringResponse>(StatusCodes.Status200OK)
                .Produces<string>(StatusCodes.Status404NotFound)
                .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError)
                .WithSummary("Delete a destination by ID")
                .WithDescription("Deletes a destination from the database using the provided ID.")
            );
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
        ExecuteAsync(
            DeleteDestinationRequest request, CancellationToken cancellationToken)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "DeleteDestinationPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            var destination = await dbContext.Destinations.SingleOrDefaultAsync(d => d.Id == request.IdDeleteDestination, cancellationToken);

            if (destination == null)
            {
                return TypedResults.NotFound($"Destination with ID {request.IdDeleteDestination} not found.");
            }

            dbContext.Destinations.Remove(destination);
            await dbContext.SaveChangesAsync(cancellationToken);
            return TypedResults.Ok(new StringResponse
            {
                Response = $"Destination with ID {request.IdDeleteDestination} has been successfully deleted."
            });
        }
    }
}
