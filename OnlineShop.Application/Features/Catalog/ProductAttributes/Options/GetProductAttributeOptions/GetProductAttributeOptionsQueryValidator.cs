using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.Options.GetProductAttributeOptions;

public sealed class GetProductAttributeOptionsQueryValidator : AbstractValidator<GetProductAttributeOptionsQuery>
{
    public GetProductAttributeOptionsQueryValidator()
    {
        RuleFor(x => x.ProductAttributeId)
            .NotEmpty();
    }
}