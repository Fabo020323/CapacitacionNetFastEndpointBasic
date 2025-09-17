using FluentValidation;
using Suntravel.Endpoint.LanguageEndpoints.LanguageRequest;

namespace Suntravel.Endpoint.LanguageEndpoints.LanguageValidators
{
    public class CreateLanguageValidator : AbstractValidator<CreateLanguageRequest>
    {
        public CreateLanguageValidator()
        {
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
