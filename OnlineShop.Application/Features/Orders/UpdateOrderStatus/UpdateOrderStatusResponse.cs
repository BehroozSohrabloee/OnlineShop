using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Orders.UpdateOrderStatus;

public class UpdateOrderStatusResponse
{
    public Guid OrderId { get; set; }

    public string OrderNumber { get; set; } = null!;

    public OrderStatus PreviousStatus { get; set; }

    public OrderStatus CurrentStatus { get; set; }

    public DateTime UpdatedAt { get; set; }
}