namespace OnlineShop.Application.Features.Catalog.ProductAttributes.GetProductAttributes;

public sealed record ProductAttributeDto(
    Guid Id,
    string Name,
    string Code,
    bool IsVariantAttribute
);