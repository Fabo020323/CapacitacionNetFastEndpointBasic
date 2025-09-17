using Suntravel.Data.Models;
using FastEndpoints;
using Suntravel.Data;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseResponse;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseRequest;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
namespace Suntravel.Endpoint.RequestBaseEndpoint
{
    [RequirePermission("UpdateRequestBasePermission", "requestbases", PermissionType.Edit, 
                  Description = "Actualizar RequestBase existentes")]
    public class UpdateRequestBaseEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
     Endpoint<UpdateRequestBaseRequest, Results<Ok<UpdateRequestBaseResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("/requestbase/{Id}/update");
            Description(x => x
                .WithName("UpdateRequestBase")
                .WithSummary("Updates a RequestBase by ID")
                .Produces<UpdateRequestBaseResponse>()
                .ProducesProblem(404)
                .Produces<string>(StatusCodes.Status404NotFound));
        }

        public override async Task<Results<Ok<UpdateRequestBaseResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
        ExecuteAsync(UpdateRequestBaseRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "UpdateRequestBasePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            var requestBase = await dbContext.RequestBases
                .FirstOrDefaultAsync(r => r.Id == req.Id, ct);

            if (requestBase == null)
            {
                return TypedResults.NotFound($"RequestBase with ID {req.Id} not found.");
            }

            if (req.Name is not null)
                requestBase.Name = req.Name;
            if (req.LastName is not null)
                requestBase.LastName = req.LastName;
            if (req.Email is not null)
                requestBase.Email = req.Email;
            if (req.Phone is not null)
                requestBase.Phone = req.Phone;
            if (req.Observations is not null)
                requestBase.Observations = req.Observations;
            if (req.DateOfJourney != default(DateTime))
                requestBase.DateOfJourney = req.DateOfJourney;
            if (req.NumberOfPeople != 0)
                requestBase.NumberOfPeople = req.NumberOfPeople;

            dbContext.RequestBases.Update(requestBase);
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new UpdateRequestBaseResponse
            {
                Id = requestBase.Id,
                Name = requestBase.Name,
                LastName = requestBase.LastName,
                DateOfJourney = requestBase.DateOfJourney,
                Email = requestBase.Email,
                NumberOfPeople = requestBase.NumberOfPeople,
                Observations = requestBase.Observations,
                Phone = requestBase.Phone
            });
        }
    }
}
