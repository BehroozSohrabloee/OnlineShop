namespace OnlineShop.Application.Features.Catalog.Products.GetProducts;

public sealed record ProductListItemDto(
    Guid Id,
    string Name,
    string Slug,
    string? ShortDescription,
    string CategoryName,
    bool IsActive,
    bool IsFeatured,
    DateTime CreatedAt,
    Guid? DefaultVariantId,
    string? DefaultVariantSKU,
    decimal? Price,
    decimal? DiscountPrice,
    int? StockQuantity,
    string? PrimaryImageUrl
);