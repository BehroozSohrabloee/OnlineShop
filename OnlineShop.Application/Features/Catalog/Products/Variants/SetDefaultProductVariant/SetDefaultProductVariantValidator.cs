using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.SetDefaultProductVariant;

public sealed class SetDefaultProductVariantValidator : AbstractValidator<SetDefaultProductVariantCommand>
{
    public SetDefaultProductVariantValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.VariantId)
            .NotEmpty();
    }
}