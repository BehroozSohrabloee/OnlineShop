namespace OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.GetProductVariantAttributeValues;

public sealed class ProductVariantAttributeValueDto
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }

    public Guid ProductAttributeId { get; set; }

    public string AttributeName { get; set; } = null!;

    public Guid? ProductAttributeOptionId { get; set; }

    public string? OptionValue { get; set; }

    public string? OptionDisplayName { get; set; }

    public string? CustomValue { get; set; }
}