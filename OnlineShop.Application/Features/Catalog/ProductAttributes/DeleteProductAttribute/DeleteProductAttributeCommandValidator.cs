using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.DeleteProductAttribute;

public sealed class DeleteProductAttributeCommandValidator : AbstractValidator<DeleteProductAttributeCommand>
{
    public DeleteProductAttributeCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}