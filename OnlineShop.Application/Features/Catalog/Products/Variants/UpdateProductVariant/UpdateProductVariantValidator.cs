using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.UpdateProductVariant;

public sealed class UpdateProductVariantValidator : AbstractValidator<UpdateProductVariantCommand>
{
    public UpdateProductVariantValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.VariantId)
            .NotEmpty();

        RuleFor(x => x.SKU)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Name)
            .MaximumLength(150);

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.DiscountPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.DiscountPrice.HasValue);

        RuleFor(x => x.DiscountPrice)
            .Must((command, discountPrice) =>
                !discountPrice.HasValue ||
                discountPrice.Value < command.Price)
            .WithMessage(
                "Discount price must be less than the original price.");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0);
    }
}