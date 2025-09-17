using FluentValidation;
using Suntravel.Endpoint.PaymentEndpoints.PaymentRequest;

namespace Suntravel.Endpoint.PaymentEndpoints.PaymentValidators;

public class CreatePaymentValidator : AbstractValidator<CreatePaymentLinkRequest>
{
    public CreatePaymentValidator()
    {
        RuleFor(x => x.Amount)
            .NotEmpty()
            .GreaterThan(0)
            .WithMessage("Amount must be greater than 0");
        
        RuleFor(x => x.CustomerEmail)
            .NotEmpty()
            .EmailAddress()
            .WithMessage("Email address must be a valid email address");
    }
}