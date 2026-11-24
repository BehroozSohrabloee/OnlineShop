
namespace OnlineShop.Application.Features.Orders.GetOrders;

public class GetOrdersResponse
{
    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages { get; set; }

    public List<OrderListItemResponse> Items { get; set; } = new();
}
