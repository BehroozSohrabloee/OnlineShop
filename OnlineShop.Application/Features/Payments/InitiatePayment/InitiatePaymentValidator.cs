using FluentValidation;

namespace OnlineShop.Application.Features.Payments.InitiatePayment;

public class InitiatePaymentValidator : AbstractValidator<InitiatePaymentCommand>
{
    public InitiatePaymentValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty()
            .WithMessage("Order ID is required.");

        RuleFor(x => x.CallbackUrl)
            .NotEmpty()
            .WithMessage("Payment callback URL is required.")
            .MaximumLength(1000);

        RuleFor(x => x.ExpirationMinutes)
    .InclusiveBetween(1, 1440)
    .WithMessage("Payment expiration must be between 1 and 1440 minutes.");
    }
}