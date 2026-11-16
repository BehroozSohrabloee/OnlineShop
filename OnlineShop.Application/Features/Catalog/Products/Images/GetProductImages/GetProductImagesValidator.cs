using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Images.GetProductImages;

public sealed class GetProductImagesValidator    : AbstractValidator<GetProductImagesQuery>
{
    public GetProductImagesValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        When(x => x.ProductVariantId.HasValue, () =>
        {
            RuleFor(x => x.ProductVariantId!.Value)
                .NotEmpty();
        });
    }
}