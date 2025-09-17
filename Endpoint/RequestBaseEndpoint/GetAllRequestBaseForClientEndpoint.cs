using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseRequest;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseResponse;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Extensions;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.RequestBaseEndpoint
{
    [RequirePermission("GetAllRequestBaseForClientPermission", "requestbases", PermissionType.ViewAll,
                  Description = "Obtener todos los RequestBase")]
    public class GetAllRequestBaseForClientEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<GetAllRequestBaseRequest, Results<Ok<PaginatedResponse<GetAllRequestBaseResponse>>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("/requestbase/all_requestbases_landing");
            Description(x => x
                .WithName("GetAllRequestBasesForClient")
                .Produces<PaginatedResponse<GetAllRequestBaseResponse>>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError));
        }

        public override async Task<Results<Ok<PaginatedResponse<GetAllRequestBaseResponse>>, ProblemDetails, UnauthorizedHttpResult>>
        ExecuteAsync(
            GetAllRequestBaseRequest request,
            CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "GetAllRequestBaseForClientPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            var requestBases = dbContext.RequestBases.AsNoTracking();

            if (!string.IsNullOrEmpty(request.Search))
            {
                var search = request.Search.ToLower();
                requestBases = requestBases.Where(r => r.Name.ToLower().Contains(search)
                || r.LastName.ToLower().Contains(search)
                || r.Email.ToLower().Contains(search)
                || r.Phone.ToLower().Contains(search));
            }

            requestBases = requestBases
                .Where(r => request.Phone == null || r.Phone.Contains(request.Phone))
                .Where(r => request.Email == null || r.Email.ToLower().Contains(request.Email.ToLower()))
                .Where(r => request.Name == null || r.Name.ToLower().Contains(request.Name.ToLower()))
                .Where(r => request.LastName == null || r.LastName.ToLower().Contains(request.LastName.ToLower()))
                .Where(r => request.NumberOfPeople == null || r.NumberOfPeople == request.NumberOfPeople)
                .Where(r => request.DateOfJourney == null || r.DateOfJourney == request.DateOfJourney)
                .Where(r => r.Email == user.Email);


            var requestBaseList = (await requestBases.ToListAsync(ct)).AsEnumerable();

            var totalCount = requestBaseList.Count();
            var page = request.Page ?? 1;
            var pageSize = request.PageSize ?? 10;

            requestBaseList = requestBaseList
                .OrderByProperty(request.SortBy!, request.IsDescending ?? false)
                .PaginatePage(page, pageSize);

            var responseData = requestBaseList.Select(r => new GetAllRequestBaseResponse
            {
                Id = r.Id,
                Name = r.Name,
                LastName = r.LastName,
                DateOfJourney = r.DateOfJourney,
                Email = r.Email,
                NumberOfPeople = r.NumberOfPeople,
                Observations = r.Observations,
                Phone = r.Phone,
                Status = r.Status,
                Amount = r.GetAmountForSpecifiedRequest(dbContext),
                ServiceId = r.ServiceId
            });

            return TypedResults.Ok(new PaginatedResponse<GetAllRequestBaseResponse>
            {
                Data = responseData,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            });
        }
    }
}
