namespace OnlineShop.Domain.Entities;

public class ProductAttributeValue
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public Guid? ProductVariantId { get; set; }

    public Guid ProductAttributeId { get; set; }

    public string Value { get; set; } = null!;

    // Navigation Properties

    public Product Product { get; set; } = null!;

    public ProductVariant? ProductVariant { get; set; }

    public ProductAttribute ProductAttribute { get; set; } = null!;
}