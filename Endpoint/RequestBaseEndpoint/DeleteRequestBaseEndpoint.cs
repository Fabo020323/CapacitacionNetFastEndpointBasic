using FastEndpoints;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseRequest;
using Suntravel.Data;
using Suntravel.Utils.Commons;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
namespace Suntravel.Endpoint.RequestBaseEndpoint
{
    [RequirePermission("DeleteRequestBasePermission", "requestbases", PermissionType.Delete,
                  Description = "Eliminar RequestBase existentes")]
    public class DeleteRequestBaseEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker)
    : Endpoint<DeleteRequestBaseRequest,
        Results<Ok<StringResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Delete("/requestbase/{IdRequestBase}/delete");
            Description(x => x
                .WithName("DeleteRequestBase")
                .WithSummary("Deletes a RequestBase by ID")
                .Produces<StringResponse>()
                .ProducesProblemDetails()
                .Produces<string>(StatusCodes.Status404NotFound));
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
            ExecuteAsync(DeleteRequestBaseRequest request, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "DeleteRequestBasePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            var requestBase = await dbContext.RequestBases
                .FirstOrDefaultAsync(r => r.Id == request.IdRequestBase, ct);

            if (requestBase == null)
            {
                return TypedResults.NotFound($"RequestBase with ID {request.IdRequestBase} not found.");
            }

            dbContext.RequestBases.Remove(requestBase);
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new StringResponse
            {
                Response = "RequestBase deleted successfully."
            });
        }
    }
}
