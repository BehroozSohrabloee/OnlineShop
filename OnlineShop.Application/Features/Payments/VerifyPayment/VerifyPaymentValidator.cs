using FluentValidation;

namespace OnlineShop.Application.Features.Payments.VerifyPayment;

public class VerifyPaymentValidator : AbstractValidator<VerifyPaymentCommand>
{
    public VerifyPaymentValidator()
    {
        RuleFor(x => x.Authority)
            .NotEmpty()
            .WithMessage("Payment authority is required.")
            .MaximumLength(200);

        RuleFor(x => x.TransactionId)
            .MaximumLength(200);
    }
}