using FastEndpoints;
using FluentValidation;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseRequest;
using Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseResponse;

namespace Suntravel.Endpoint.RequestBaseEndpoint.Validators;

public class UpdateRequestStatusRequestValidator : Validator<UpdateRequestStatusRequest>
{
    public UpdateRequestStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Status not valid");
    }
}