using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Features.CustomerOrders.GetCustomerOrderById;
using OnlineShop.Application.Features.CustomerOrders.GetCustomerOrders;

namespace OnlineShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomerOrdersController : ControllerBase
{
    private readonly ISender _sender;

    public CustomerOrdersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetCustomerOrdersQuery query, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(query, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetCustomerOrderByIdQuery { Id = id },
            cancellationToken);

        return Ok(result);
    }
}