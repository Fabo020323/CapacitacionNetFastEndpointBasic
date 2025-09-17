using FluentValidation;

using Suntravel.Endpoint.ServiceEnpoints.ServiceRequest;

namespace Suntravel.Endpoint.ServiceEnpoints.ServicesValidators
{
    public class CreateServiceValidator : AbstractValidator<CreateServiceRequest>
    {
        public CreateServiceValidator()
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

            RuleFor(r => r.PrincipalImage)
                .NotNull()
                .Must(file => file.Length > 0)
                .WithMessage("A principal image is required.");
        }
    }
}
