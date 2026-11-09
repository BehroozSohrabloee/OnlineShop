
namespace OnlineShop.Domain.Entities;

public class ProductAttributeOption
{
    public Guid Id { get; set; }

    public Guid ProductAttributeId { get; set; }

    // Internal value (Black, White, XL, ...)
    public string Value { get; set; } = null!;

    // Display value (مشکی، سفید، ...)
    public string? DisplayName { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation Properties

    public ProductAttribute ProductAttribute { get; set; } = null!;

    public ICollection<ProductAttributeValue> ProductAttributeValues { get; set; } = new List<ProductAttributeValue>();

    public ICollection<ProductVariantAttributeValue> ProductVariantAttributeValues { get; set; } = new List<ProductVariantAttributeValue>();
}
