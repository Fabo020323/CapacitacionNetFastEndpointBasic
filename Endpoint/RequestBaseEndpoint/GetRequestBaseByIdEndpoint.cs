using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseRequest;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseResponse;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
using Suntravel.Utils.Extensions;

namespace Suntravel.Endpoint.RequestBaseEndpoint
{
    [RequirePermission("GetRequestBaseByIdPermission", "requestbases", PermissionType.ViewDetails, 
                  Description = "Obtener un RequestBase por ID")]
    public class GetRequestBaseByIdEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<GetRequestBaseByIdRequest, Results<Ok<GetRequestBaseByIdResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("/requestbase/{IdRequestBase}/get_by_id");
            Description(x => x
                .WithName("GetRequestBaseById")
                .WithSummary("Gets a RequestBase by ID")
                .Produces<GetRequestBaseByIdResponse>()
                .ProducesProblem(404)
                .Produces<string>(StatusCodes.Status404NotFound));
        }

        public override async Task<Results<Ok<GetRequestBaseByIdResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
            ExecuteAsync(GetRequestBaseByIdRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "GetRequestBaseByIdPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            var requestBase = await dbContext.RequestBases
                .FirstOrDefaultAsync(r => r.Id == req.IdRequestBase, ct);

            if (requestBase == null)
            {
                return TypedResults.NotFound($"RequestBase with ID {req.IdRequestBase} not found.");
            }

            return TypedResults.Ok(new GetRequestBaseByIdResponse
            {
                Id = requestBase.Id,
                Name = requestBase.Name,
                LastName = requestBase.LastName,
                DateOfJourney = requestBase.DateOfJourney,
                Email = requestBase.Email,
                NumberOfPeople = requestBase.NumberOfPeople,
                ServiceId = requestBase.ServiceId,
                Observations = requestBase.Observations,
                Phone = requestBase.Phone,
                Status = requestBase.Status,
                Amount = requestBase.GetAmountForSpecifiedRequest(dbContext)
            });
        }
    }
}
