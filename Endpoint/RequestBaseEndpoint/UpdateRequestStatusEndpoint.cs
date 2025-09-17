using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Models;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseRequest;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseResponse;

namespace Suntravel.Endpoint.RequestBaseEndpoint;

public class UpdateRequestStatusEndpoint(SuntravelDbContext _ctx, ILogger<UpdateRequestStatusEndpoint> _logger) 
    : Endpoint<UpdateRequestStatusRequest, Results<Ok<UpdateRequestStatusResponse>, NotFound<string>, ProblemHttpResult, UnauthorizedHttpResult>>
{
    public override void Configure()
    {
        Post("/requestbase/update_request_status_landing");
        Description(x => x
            .WithName("Update request status")
            .WithSummary("Actualiza el estado de una request")
            .Produces<UpdateRequestStatusResponse>()
            .ProducesProblem(400)
            .Produces<string>(StatusCodes.Status400BadRequest));
    }

    public override async Task<Results<Ok<UpdateRequestStatusResponse>, NotFound<string>, ProblemHttpResult, UnauthorizedHttpResult>> ExecuteAsync(UpdateRequestStatusRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Handling {requestName} : {@request}", nameof(UpdateRequestStatusRequest), request);

        var requestDb = await _ctx.RequestBases
            .Where(requestbase => requestbase.Id == request.RequestId)
            .SingleOrDefaultAsync(cancellationToken: ct);

        _logger.LogInformation("Validating {requestName} : {@request}", nameof(UpdateRequestStatusRequest), request);

        if (ValidUpdateRequestStatus(requestDb,request.Status))
        {
            requestDb!.Status = request.Status;
            await _ctx.SaveChangesAsync(ct);

            var response = new UpdateRequestStatusResponse
            (
                $"Updated {nameof(RequestStatus)} for request with id : {request.RequestId}",
                true);
            
            _logger.LogInformation("Request {requestName} handled {@response}", nameof(UpdateRequestStatusRequest), response);
        
            return TypedResults.Ok(response);
        }
        
        _logger.LogError("Request {requestName} not valid",nameof(UpdateRequestStatusRequest));
        _logger.LogInformation("Request {requestName} not handled {@response}", nameof(UpdateRequestStatusRequest), request);
        
        return TypedResults.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Bad Request");
    }
    
    
    private bool HaveValidStatusTransition(RequestStatus oldStatus, RequestStatus newStatus)
    {
        var validTransitions = new Dictionary<RequestStatus, RequestStatus[]>
        {
            [RequestStatus.QuoteCompleted] = new[] { RequestStatus.Accepted, RequestStatus.Failed, RequestStatus.Completed, RequestStatus.Cancelled, RequestStatus.Created},
            [RequestStatus.Accepted] = new[] { RequestStatus.Completed, RequestStatus.Failed, RequestStatus.Cancelled, RequestStatus.QuoteCompleted, RequestStatus.Created},
            [RequestStatus.Completed] = new[] { RequestStatus.Failed, RequestStatus.Cancelled, RequestStatus.QuoteCompleted, RequestStatus.Accepted, RequestStatus.Created},
            [RequestStatus.Failed] = new[] { RequestStatus.Cancelled, RequestStatus.QuoteCompleted, RequestStatus.Created, RequestStatus.Accepted,RequestStatus.Completed},
            [RequestStatus.Created] = new[] { RequestStatus.Cancelled, RequestStatus.QuoteCompleted, RequestStatus.Failed, RequestStatus.Accepted,RequestStatus.Completed},
            [RequestStatus.Cancelled] = new[] { RequestStatus.Failed, RequestStatus.QuoteCompleted, RequestStatus.Created, RequestStatus.Accepted,RequestStatus.Completed},
        };
        
        return validTransitions.ContainsKey(oldStatus) && 
               validTransitions[oldStatus].Contains(newStatus);
    }

    private bool ValidUpdateRequestStatus(RequestBase? requestDb,RequestStatus status)
    {
        if (requestDb is null)
            return false;
        
        return HaveValidStatusTransition( requestDb.Status,status);
    }
}