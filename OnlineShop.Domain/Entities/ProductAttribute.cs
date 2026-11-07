using OnlineShop.Domain.Enums;

namespace OnlineShop.Domain.Entities;

public class ProductAttribute
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;

    public AttributeDataType DataType { get; set; }

    public bool IsVariantAttribute { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation Properties

    public ICollection<ProductAttributeValue> Values { get; set; }
        = new List<ProductAttributeValue>();
}