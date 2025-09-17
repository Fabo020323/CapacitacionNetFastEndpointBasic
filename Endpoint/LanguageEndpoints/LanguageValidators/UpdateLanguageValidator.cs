using FluentValidation;
using Suntravel.Endpoint.LanguageEndpoints.LanguageRequest;

namespace Suntravel.Endpoint.LanguageEndpoints.LanguageValidators
{
    public class UpdateLanguageValidator : AbstractValidator<UpdateLanguageRequest>
    {
        public UpdateLanguageValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Invalid language ID");

            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage("Language code is required")
                .Length(2, 10)
                .WithMessage("Language code must be between 2 and 10 characters")
                .Matches("^[a-zA-Z-]+$")
                .WithMessage("Language code can only contain letters and hyphens");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Language name is required")
                .Length(2, 100)
                .WithMessage("Language name must be between 2 and 100 characters");
        }
    }
}
