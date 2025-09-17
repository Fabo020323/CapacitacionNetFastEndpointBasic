using Suntravel.Data;
using Suntravel.Services.MinioService;
using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Utils.Commons;
using Suntravel.Endpoint.ServiceEnpoints.ServiceRequest;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
namespace Suntravel.Endpoint.ServiceEnpoints
{
    [RequirePermission("DeleteServicePermission", "services", PermissionType.Delete,
                  Description = "Eliminar servicios existentes")]
    public class DeleteServiceEndpoint(SuntravelDbContext dbContext, IBlobServices blobServices, PermissionChecker permissionChecker) :
        Endpoint<DeleteServiceRequest, Results<Ok<StringResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Delete("/service/{IdDeleteService}/delete");
            Description(x => x
                .WithName("DeleteService")
                .WithSummary("Deletes a service by ID")
                .Produces<StringResponse>()
                .ProducesProblemDetails()
                .Produces<string>(StatusCodes.Status404NotFound));
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
            ExecuteAsync(DeleteServiceRequest request, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "DeleteServicePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            var service = await dbContext.Services
                .FirstOrDefaultAsync(s => s.Id == request.IdDeleteService, ct);
            
            if (service == null)
            {
                return TypedResults.NotFound($"Service with ID {request.IdDeleteService} not found.");
            }

            // Delete only the service, keep translations
            dbContext.Services.Remove(service);
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new StringResponse { Response = "Service deleted successfully." });
        }
    }
}
