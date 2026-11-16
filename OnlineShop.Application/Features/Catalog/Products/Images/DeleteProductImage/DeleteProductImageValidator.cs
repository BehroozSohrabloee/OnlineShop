using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Images.DeleteProductImage;

public sealed class DeleteProductImageValidator : AbstractValidator<DeleteProductImageCommand>
{
    public DeleteProductImageValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.ImageId)
            .NotEmpty();
    }
}