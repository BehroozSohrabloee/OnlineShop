using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariants;

public sealed class GetProductVariantsQueryValidator    : AbstractValidator<GetProductVariantsQuery>
{
    public GetProductVariantsQueryValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();
    }
}