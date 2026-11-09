
namespace OnlineShop.Domain.Entities;

public class ProductAttributeValue
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public Guid ProductAttributeId { get; set; }

    public Guid? ProductAttributeOptionId { get; set; }

    public string? CustomValue { get; set; }

    // Navigation Properties

    public Product Product { get; set; } = null!;

    public ProductAttribute ProductAttribute { get; set; } = null!;

    public ProductAttributeOption? ProductAttributeOption { get; set; }
}
