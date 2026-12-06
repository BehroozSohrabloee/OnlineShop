using MediatR;
using OnlineShop.Application.Features.Orders.GetOrders;

namespace OnlineShop.Application.Features.CustomerOrders.GetCustomerOrders;

public class GetCustomerOrdersQuery : IRequest<GetOrdersResponse>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}