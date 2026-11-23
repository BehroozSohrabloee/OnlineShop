
namespace OnlineShop.Application.Features.Carts.DTOs;

public class CartDto
{
    public Guid Id { get; set; }

    public List<CartItemDto> Items { get; set; } = [];

    public int TotalItems => Items.Sum(x => x.Quantity);

    public decimal TotalPrice => Items.Sum(x => x.TotalPrice);

    public decimal TotalDiscount =>
        Items.Sum(x => (x.OriginalPrice - x.UnitPrice) * x.Quantity);
}
