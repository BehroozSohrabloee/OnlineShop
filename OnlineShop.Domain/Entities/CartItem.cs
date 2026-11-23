
namespace OnlineShop.Domain.Entities;

public class CartItem
{
    public Guid Id { get; set; }

    public Guid CartId { get; set; }

    public Guid ProductVariantId { get; set; }

    public int Quantity { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public Cart Cart { get; set; } = null!;

    public ProductVariant ProductVariant { get; set; } = null!;
}
