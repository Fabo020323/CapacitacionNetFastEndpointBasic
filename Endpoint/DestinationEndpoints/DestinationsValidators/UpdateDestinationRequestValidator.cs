using System.Data;
using FluentValidation;
using Suntravel.Endpoint.DestinationEndpoints.DestinationRequest;

namespace Suntravel.Endpoint.DestinationEndpoints.DestinationsValidators;

public class UpdateDestinationRequestValidator : AbstractValidator<UpdateDestinationRequest>
{
    public UpdateDestinationRequestValidator()
    {
        RuleFor(request => request.LanguageCodeUpdateSearch)
            .NotEmpty()
            .MaximumLength(2)
            .WithMessage("Language code search length must be at least 2");
        
        RuleFor(request => request.Description)
            .NotEmpty()
            .WithMessage("Description is required");
        
        RuleFor(request => request.LanguageCodeUpdateUpdate)
            .NotEmpty()
            .MaximumLength(2)
            .WithMessage("Language code update length must be at least 2");
    }
}