
namespace OnlineShop.Application.Features.Orders.GetOrderById;

public class OrderItemDetailsResponse
{
    public Guid ProductVariantId { get; set; }

    public string ProductName { get; set; } = null!;

    public string VariantName { get; set; } = null!;

    public string SKU { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public decimal? DiscountPrice { get; set; }

    public decimal FinalUnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal TotalPrice { get; set; }
}
