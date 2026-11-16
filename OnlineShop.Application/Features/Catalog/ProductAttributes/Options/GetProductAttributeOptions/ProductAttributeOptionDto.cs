namespace OnlineShop.Application.Features.Catalog.ProductAttributes.Options.GetProductAttributeOptions;

public sealed record ProductAttributeOptionDto(
    Guid Id,
    Guid ProductAttributeId,
    string Value,
    string? DisplayName,
    int DisplayOrder,
    bool IsActive
);