
using MediatR;

namespace OnlineShop.Application.Features.Orders.GetOrders;

public class GetOrdersQuery : IRequest<GetOrdersResponse>
{
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
