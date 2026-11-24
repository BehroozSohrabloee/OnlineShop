
using FluentValidation;

namespace OnlineShop.Application.Features.Orders.CreateOrder;

public class CreateOrderValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderValidator()
    {
        // Cart Validation
        RuleFor(x => x.CartId)
            .NotEmpty()
            .WithMessage("Cart ID is required.");

        // Customer Information
        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .WithMessage("Customer name is required.")
            .MaximumLength(200)
            .WithMessage("Customer name cannot exceed 200 characters.");

        RuleFor(x => x.Mobile)
            .NotEmpty()
            .WithMessage("Mobile number is required.")
            .MaximumLength(20)
            .WithMessage("Mobile number cannot exceed 20 characters.")
            .MinimumLength(10)
            .WithMessage("Mobile number must contain at least 10 characters.");

        // Shipping Information
        RuleFor(x => x.ShippingAddress)
            .NotEmpty()
            .WithMessage("Shipping address is required.")
            .MaximumLength(1000)
            .WithMessage("Shipping address cannot exceed 1000 characters.");

        RuleFor(x => x.PostalCode)
            .MaximumLength(20)
            .WithMessage("Postal code cannot exceed 20 characters.");

        RuleFor(x => x.IdempotencyKey)
    .NotEmpty()
    .WithMessage("Idempotency key is required.")
    .MaximumLength(100)
    .WithMessage("Idempotency key cannot exceed 100 characters.");
    }
}
