using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.Options.DeleteProductAttributeOption;

public sealed class DeleteProductAttributeOptionCommandValidator : AbstractValidator<DeleteProductAttributeOptionCommand>
{
    public DeleteProductAttributeOptionCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}