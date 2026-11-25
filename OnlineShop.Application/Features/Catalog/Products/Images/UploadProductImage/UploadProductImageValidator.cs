
using FluentValidation;

namespace OnlineShop.Application.Features.Catalog.Products.Images.UploadProductImage;

public sealed class UploadProductImageValidator    : AbstractValidator<UploadProductImageCommand>
{
    private static readonly string[] AllowedExtensions =
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    public UploadProductImageValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty();

        RuleFor(x => x.File)
            .NotNull()
            .Must(file => file is { Length: > 0 })
            .WithMessage("Please select an image.")
            .Must(file => file == null || file.Length <= 5 * 1024 * 1024)
            .WithMessage("Image size cannot exceed 5 MB.")
            .Must(file =>
                file == null ||
                AllowedExtensions.Contains(
                    Path.GetExtension(file.FileName).ToLowerInvariant()))
            .WithMessage("Only JPG, JPEG, PNG and WEBP images are allowed.");

        RuleFor(x => x.ProductVariantId)
            .Must(id => !id.HasValue || id.Value != Guid.Empty)
            .WithMessage("Invalid product variant.");

        RuleFor(x => x.AltText)
            .MaximumLength(250);

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0);
    }
}
