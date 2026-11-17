using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.UpdateProductVariantAttributeValue;

public sealed class UpdateProductVariantAttributeValueCommandValidator    : AbstractValidator<UpdateProductVariantAttributeValueCommand>
{
    public UpdateProductVariantAttributeValueCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.ProductVariantId)
            .NotEmpty();

        RuleFor(x => x.ProductVariantAttributeValueId)
            .NotEmpty();

        RuleFor(x => x)
            .Must(x =>
                (x.ProductAttributeOptionId.HasValue && x.CustomValue is null)
                ||
                (!x.ProductAttributeOptionId.HasValue &&
                 !string.IsNullOrWhiteSpace(x.CustomValue)))
            .WithMessage(
                "Exactly one of ProductAttributeOptionId or CustomValue must be provided.");

        RuleFor(x => x.ProductAttributeOptionId)
            .Must(x => !x.HasValue || x.Value != Guid.Empty)
            .WithMessage("ProductAttributeOptionId cannot be empty.");

        RuleFor(x => x.CustomValue)
            .MaximumLength(500)
            .When(x => x.CustomValue is not null);
    }
}