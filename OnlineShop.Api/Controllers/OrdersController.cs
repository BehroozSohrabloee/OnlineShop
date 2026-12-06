
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Features.Orders.CreateOrder;
using OnlineShop.Application.Features.Orders.GetOrderById;
using OnlineShop.Application.Features.Orders.GetOrders;
using OnlineShop.Application.Features.Orders.UpdateOrderStatus;

namespace OnlineShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly ISender _sender;

    public OrdersController(ISender sender)
    {
        _sender = sender;
    }

    // POST: api/orders
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(CreateOrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CreateOrderResponse>> Create([FromBody] CreateOrderCommand command, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return BadRequest("Idempotency-Key header is required.");
        }

        command.IdempotencyKey = idempotencyKey ?? string.Empty;

        var response = await _sender.Send(
            command,
            cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            response);
    }

    // GET: api/orders
    [HttpGet]
    [ProducesResponseType(typeof(GetOrdersResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetOrdersResponse>> GetAll([FromQuery] GetOrdersQuery query, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(
            query,
            cancellationToken);

        return Ok(response);
    }

    // GET: api/orders/{id}
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderDetailsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDetailsResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(
            new GetOrderByIdQuery
            {
                Id = id
            },
            cancellationToken);

        return Ok(response);
    }

    [HttpPut("{id:guid}/status")]
    [ProducesResponseType(
    typeof(UpdateOrderStatusResponse),
    StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UpdateOrderStatusResponse>> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusCommand command, CancellationToken cancellationToken)
    {
        command.OrderId = id;

        var response = await _sender.Send(
            command,
            cancellationToken);

        return Ok(response);
    }
}
