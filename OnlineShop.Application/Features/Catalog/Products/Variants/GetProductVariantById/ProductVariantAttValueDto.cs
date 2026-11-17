namespace OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariantById;

public sealed class ProductVariantAttValueDto
{
    public Guid Id { get; set; }

    public Guid ProductAttributeId { get; set; }

    public string AttributeName { get; set; } = null!;

    public Guid? ProductAttributeOptionId { get; set; }

    public string? OptionValue { get; set; }

    public string? OptionDisplayName { get; set; }

    public string? CustomValue { get; set; }
}