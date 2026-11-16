using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.Options.CreateProductAttributeOption;

public sealed class CreateProductAttributeOptionCommandValidator : AbstractValidator<CreateProductAttributeOptionCommand>
{
    public CreateProductAttributeOptionCommandValidator()
    {
        RuleFor(x => x.ProductAttributeId)
            .NotEmpty();

        RuleFor(x => x.Value)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.DisplayName)
            .MaximumLength(200);

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0);
    }
}