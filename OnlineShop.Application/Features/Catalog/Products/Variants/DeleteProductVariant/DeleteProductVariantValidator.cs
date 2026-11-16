using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.DeleteProductVariant;

public sealed class DeleteProductVariantValidator : AbstractValidator<DeleteProductVariantCommand>
{
    public DeleteProductVariantValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.VariantId)
            .NotEmpty();
    }
}