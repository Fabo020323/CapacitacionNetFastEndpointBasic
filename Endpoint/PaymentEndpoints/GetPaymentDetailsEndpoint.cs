using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Abstractions;
using Suntravel.Behaviors;
using Suntravel.Data;
using Suntravel.Data.Models;
using Suntravel.Endpoint.PaymentEndpoints.PaymentRequest;
using Suntravel.Endpoint.PaymentEndpoints.PaymentResponse;
using Suntravel.Services.PaymentService;
using Suntravel.Utils.Authorization;

namespace Suntravel.Endpoint.PaymentEndpoints;

public class GetPaymentDetailsEndpoint 
    : Endpoint<GetPaymentDetailsRequest, Results<Ok<GetPaymentDetailsResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
{
    private readonly SuntravelDbContext _ctx;
    private readonly ILogger<GetPaymentDetailsEndpoint> _logger;
    private readonly PermissionChecker _permissionChecker;
    private readonly RequestPipeline _requestPipeline;

    public GetPaymentDetailsEndpoint(SuntravelDbContext ctx, ILogger<GetPaymentDetailsEndpoint> logger, PermissionChecker permissionChecker, RequestPipeline requestPipeline)
    {
        _ctx = ctx;
        _logger = logger;
        _permissionChecker = permissionChecker;
        _requestPipeline = requestPipeline;
    }

    public override void Configure()
    {
        Get("/payments/");
        AllowAnonymous();
        Description(builder => builder
            .WithName("Get Payment Details")
            .WithTags("Payments")
            .Produces<GetPaymentDetailsResponse>()
            .Produces(StatusCodes.Status404NotFound)
            .Produces<ValidationProblem>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError)
        );
    }

    public override Task<Results<Ok<GetPaymentDetailsResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>> ExecuteAsync(GetPaymentDetailsRequest req, CancellationToken ct)
    {
        return base.ExecuteAsync(req, ct);
    }

    // public override async Task<Results<Ok<GetPaymentDetailsResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>> ExecuteAsync(GetPaymentDetailsRequest req, CancellationToken ct)
    // {
    //     var userId = _permissionChecker.GetUserIdFromContext(HttpContext);
    //     if (userId == null)
    //     {
    //         return TypedResults.Unauthorized();
    //     }
    //     
    //     var response = await _requestPipeline.Execute<GetPaymentDetailsRequest, GetPaymentDetailsResponse>(
    //         req,
    //         ct);
    //     
    //     if(response is null)
    //         return TypedResults.NotFound("No payment found");
    //     
    //     return TypedResults.Ok(response);
    // }
}

