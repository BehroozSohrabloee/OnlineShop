
using MediatR;

namespace OnlineShop.Application.Features.Orders.GetOrderById;

public class GetOrderByIdQuery : IRequest<OrderDetailsResponse>
{
    public Guid Id { get; set; }
}
