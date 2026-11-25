using MediatR;
using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Orders.UpdateOrderStatus;

public class UpdateOrderStatusCommand : IRequest<UpdateOrderStatusResponse>
{
    public Guid OrderId { get; set; }

    public OrderStatus NewStatus { get; set; }
}