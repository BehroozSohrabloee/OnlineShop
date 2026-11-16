using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.UpdateProductAttribute;

public sealed class UpdateProductAttributeCommandValidator    : AbstractValidator<UpdateProductAttributeCommand>
{
    public UpdateProductAttributeCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(100)
            .Matches("^[a-zA-Z0-9_-]+$")
            .WithMessage("Code can only contain letters, numbers, underscores and hyphens.");
    }
}