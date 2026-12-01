namespace OnlineShop.Application.Features.Catalog.Products.GetProductById;

public sealed record ProductDetailsDto(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    string? ShortDescription,
    Guid CategoryId,
    string CategoryName,
    bool IsActive,
    bool IsFeatured,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyCollection<ProductVariantDetailsDto> Variants,
    IReadOnlyCollection<ProductImageDto> Images,
    IReadOnlyCollection<ProductAttributeDto> Attributes
);

public sealed record ProductVariantDetailsDto(
    Guid Id,
    string SKU,
    string? Name,
    decimal Price,
    decimal? DiscountPrice,
    int StockQuantity,
    bool IsDefault,
    bool IsActive,
    IReadOnlyCollection<ProductVariantAttributeDto> Attributes,
    IReadOnlyCollection<ProductImageDto> Images
);

public sealed record ProductImageDto(
    Guid Id,
    string ImageUrl,
    string? AltText,
    bool IsPrimary,
    int DisplayOrder
);

public sealed record ProductAttributeDto(
        Guid Id,
    Guid AttributeId,
    string AttributeName,
     Guid? ProductAttributeOptionId,
    string? Value,
    string? OptionName
);

public sealed record ProductVariantAttributeDto(
        Guid Id,
    Guid AttributeId,
    string AttributeName,
    Guid? ProductAttributeOptionId,
    string? Value,
    string? OptionName
);