
using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.CreateProduct;

public sealed class CreateProductVariantValidator
    : AbstractValidator<CreateProductVariantDto>
{
    public CreateProductVariantValidator()
    {
        RuleFor(x => x.SKU)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(sku => !string.IsNullOrWhiteSpace(sku))
            .WithMessage("SKU cannot contain only whitespace.")
            .MaximumLength(100);

        RuleFor(x => x.Name)
            .MaximumLength(150);

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.DiscountPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.DiscountPrice.HasValue);

        RuleFor(x => x.DiscountPrice)
            .Must((variant, discountPrice) =>
                !discountPrice.HasValue ||
                discountPrice.Value < variant.Price)
            .WithMessage("Discount price must be less than the original price.");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0);
    }
}
