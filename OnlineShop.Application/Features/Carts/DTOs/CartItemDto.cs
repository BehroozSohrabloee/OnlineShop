
namespace OnlineShop.Application.Features.Carts.DTOs;

public class CartItemDto
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }

    public Guid ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string VariantName { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public int Quantity { get; set; }

    public int StockQuantity { get; set; }

    public bool IsAvailable { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal OriginalPrice { get; set; }

    public decimal TotalPrice => UnitPrice * Quantity;
}
