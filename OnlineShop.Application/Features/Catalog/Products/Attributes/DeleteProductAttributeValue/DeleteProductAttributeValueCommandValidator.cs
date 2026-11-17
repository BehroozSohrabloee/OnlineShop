using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Attributes.DeleteProductAttributeValue;

public sealed class DeleteProductAttributeValueCommandValidator    : AbstractValidator<DeleteProductAttributeValueCommand>
{
    public DeleteProductAttributeValueCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.ProductAttributeValueId)
            .NotEmpty();
    }
}