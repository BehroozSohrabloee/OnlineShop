using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariantById;

public sealed class GetProductVariantByIdQueryValidator : AbstractValidator<GetProductVariantByIdQuery>
{
    public GetProductVariantByIdQueryValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.ProductVariantId)
            .NotEmpty();
    }
}