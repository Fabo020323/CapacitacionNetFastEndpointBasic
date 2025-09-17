using FluentValidation;

using Suntravel.Endpoint.BlogEndpoints.BlogRequest;

namespace Suntravel.Endpoint.BlogEndpoints.BlogValidators
{
    public class CreateBlogValidator: AbstractValidator<CreateBlogRequest>
    {
        public CreateBlogValidator()
        {
            RuleFor(x => x.PrincipalImage)
                .NotNull()
                .WithMessage("Principal image is required.")
                .Must(file => file.Length > 0)
                .WithMessage("Principal image must not be empty.");
            RuleFor(x => x.Images)
                .Must(files => files == null || files.All(file => file.Length > 0))
                .WithMessage("All images must not be empty.");
            RuleFor(x => x.LanguageCode)
                .NotEmpty()
                .WithMessage("Language code is required.");
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required.");
            RuleFor(x => x.HTMlContent)
                .NotEmpty()
                .WithMessage("HTML content is required.");
        }
    }
}
