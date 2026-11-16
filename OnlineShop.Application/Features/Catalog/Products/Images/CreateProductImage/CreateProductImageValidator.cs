using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Images.CreateProductImage;

public sealed class CreateProductImageValidator : AbstractValidator<CreateProductImageCommand>
{
    public CreateProductImageValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.ImageUrl)
            .NotEmpty()
            .MaximumLength(1000);

        RuleFor(x => x.AltText)
            .MaximumLength(250);

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0);
    }
}