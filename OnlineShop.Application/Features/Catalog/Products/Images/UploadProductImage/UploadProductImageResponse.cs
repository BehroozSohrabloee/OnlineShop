
namespace OnlineShop.Application.Features.Catalog.Products.Images.UploadProductImage;

public sealed record UploadProductImageResponse(
    Guid Id,
    Guid ProductId,
    Guid? ProductVariantId,
    string ImageUrl,
    string? AltText,
    bool IsPrimary,
    int DisplayOrder,
    DateTime CreatedAt
);
