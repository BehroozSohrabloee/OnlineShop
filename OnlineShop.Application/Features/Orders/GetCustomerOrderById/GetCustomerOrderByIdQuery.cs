using MediatR;
using OnlineShop.Application.Features.Orders.GetOrderById;

namespace OnlineShop.Application.Features.CustomerOrders.GetCustomerOrderById;

public class GetCustomerOrderByIdQuery : IRequest<OrderDetailsResponse>
{
    public Guid Id { get; set; }
}