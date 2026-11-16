using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.CreateProductAttribute;

public sealed class CreateProductAttributeCommandValidator : AbstractValidator<CreateProductAttributeCommand>
{
    public CreateProductAttributeCommandValidator()
    {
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