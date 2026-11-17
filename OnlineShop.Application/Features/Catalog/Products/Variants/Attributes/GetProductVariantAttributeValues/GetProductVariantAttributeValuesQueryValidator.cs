using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.GetProductVariantAttributeValues;

public sealed class GetProductVariantAttributeValuesQueryValidator    : AbstractValidator<GetProductVariantAttributeValuesQuery>
{
    public GetProductVariantAttributeValuesQueryValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.ProductVariantId)
            .NotEmpty();
    }
}