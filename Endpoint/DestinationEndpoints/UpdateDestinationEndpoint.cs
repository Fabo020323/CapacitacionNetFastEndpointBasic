using FastEndpoints;
using Suntravel.Utils.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Behaviors;
using Suntravel.Data;
using Suntravel.Endpoint.DestinationEndpoints.DestinationRequest;
using Suntravel.Endpoint.DestinationEndpoints.DestinationResponse;
using Suntravel.Services.MinioService;
using Suntravel.Data.Models.Users;
using Suntravel.Data.Attributes;
using Suntravel.Utils;

namespace Suntravel.Endpoint.DestinationEndpoints
{
    [RequirePermission("UpdateDestinationPermission", "destinations", PermissionType.Edit, 
                  Description = "Actualizar destino")]
    public class UpdateDestinationEndpoint(SuntravelDbContext dbContext, IBlobServices blobServices, PermissionChecker permissionChecker, RequestPipeline pipeline) :
        Endpoint<UpdateDestinationRequest, Results<Ok<UpdateDestinationsResponse>, NotFound<string>, ProblemHttpResult, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("/destination/{IdDestinationUpdate}/update");
            Description(x => x
                .WithName("UpdateDestination")
                .Produces<UpdateDestinationsResponse>()
                .ProducesProblem(404)
                .ProducesProblem(500));
            AllowFileUploads();

        }

        public override async Task<Results<Ok<UpdateDestinationsResponse>, NotFound<string>, ProblemHttpResult, UnauthorizedHttpResult>>
         ExecuteAsync(
            UpdateDestinationRequest request, CancellationToken ct)
        {
            // Validamos usuario
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "UpdateDestinationPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Enviamos la request al pipeline
            // Logging -> Validation -> Transaction -> Response
            var result = await pipeline
                .Execute<UpdateDestinationRequest, UpdateDestinationsResponse>(request,ct);

            if (!result.IsSuccessful(out var responseData))
            {
                //Vemos que tipo de error nos devuelve nuestro pipeline
                if(result.Code == 404)
                    return TypedResults.NotFound(result.Message);
                
                if(result.Code == 400)
                    return TypedResults.Problem(
                    detail: result.Details,
                    statusCode: StatusCodes.Status400BadRequest,
                    title: result.Message);
            }
            
            return TypedResults.Ok(responseData);
        }
    }


}
