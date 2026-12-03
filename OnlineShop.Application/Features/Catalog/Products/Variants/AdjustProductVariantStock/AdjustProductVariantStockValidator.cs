using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.AdjustProductVariantStock;

public sealed class AdjustProductVariantStockValidator : AbstractValidator<AdjustProductVariantStockCommand>
{
    public AdjustProductVariantStockValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.VariantId)
            .NotEmpty();

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.");

        RuleFor(x => x.Operation)
            .Must(x => x == "Increase" || x == "Decrease")
            .WithMessage("Operation must be Increase or Decrease.");
        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.");

        RuleFor(x => x.Operation)
            .Must(x => x == "Increase" || x == "Decrease")
            .WithMessage("Operation must be Increase or Decrease.");
    }
}