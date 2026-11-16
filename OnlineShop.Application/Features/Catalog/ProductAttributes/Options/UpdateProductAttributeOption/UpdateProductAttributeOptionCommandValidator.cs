using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.Options.UpdateProductAttributeOption;

public sealed class UpdateProductAttributeOptionCommandValidator : AbstractValidator<UpdateProductAttributeOptionCommand>
{
    public UpdateProductAttributeOptionCommandValidator()
    {
        RuleFor(x => x.Id)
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