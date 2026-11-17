using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.DeleteProductVariantAttributeValue;

public sealed class DeleteProductVariantAttributeValueCommandValidator : AbstractValidator<DeleteProductVariantAttributeValueCommand>
{
    public DeleteProductVariantAttributeValueCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.ProductVariantId)
            .NotEmpty();

        RuleFor(x => x.ProductVariantAttributeValueId)
            .NotEmpty();
    }
}