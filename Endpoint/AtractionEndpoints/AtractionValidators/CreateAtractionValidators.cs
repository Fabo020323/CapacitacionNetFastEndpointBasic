using FluentValidation;

using Suntravel.Endpoint.AtractionEndpoints.AtractionRequest;

namespace Suntravel.Endpoint.AtractionEndpoints.AtractionValidators
{
    public class CreateAtractionValidators: AbstractValidator<CreateAtractionRequest>
    {
        public CreateAtractionValidators()
        {
            RuleFor(r => r.LanguageCode)
                .NotEmpty()
                .Length(2)
                .WithMessage("Language code must be a 2-letter code (e.g., 'es', 'en').");
            RuleFor(r => r.Name)
                .NotEmpty()
                .WithMessage("Name is required.");
            RuleFor(r => r.Description)
                .NotEmpty()
                .WithMessage("Description is required.");
            RuleFor(r => r.Image)
                .NotNull()
                .Must(file => file.Length > 0)
                .WithMessage("A principal image is required.");
        }
    }
}
