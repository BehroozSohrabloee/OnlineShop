
namespace OnlineShop.Domain.Entities;

public class ProductVariantAttributeValue
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }

    public Guid ProductAttributeId { get; set; }

    public Guid? ProductAttributeOptionId { get; set; }

    // Used when a predefined option is not selected
    public string? CustomValue { get; set; }

    // Navigation Properties

    public ProductVariant ProductVariant { get; set; } = null!;

    public ProductAttribute ProductAttribute { get; set; } = null!;

    public ProductAttributeOption? ProductAttributeOption { get; set; }
}
