namespace OnlineShop.Application.Features.Catalog.Products.Images.GetProductImages;

public sealed record ProductImageDto(
    Guid Id,
    Guid ProductId,
    Guid? ProductVariantId,
    string ImageUrl,
    string? AltText,
    bool IsPrimary,
    int DisplayOrder,
    DateTime CreatedAt
);