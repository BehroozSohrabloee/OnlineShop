using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Features.CustomerAddresses.CreateCustomerAddress;
using OnlineShop.Application.Features.CustomerAddresses.DeleteCustomerAddress;
using OnlineShop.Application.Features.CustomerAddresses.GetCustomerAddresses;
using OnlineShop.Application.Features.CustomerAddresses.SetDefaultCustomerAddress;
using OnlineShop.Application.Features.CustomerAddresses.UpdateCustomerAddress;

namespace OnlineShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomerAddressesController : ControllerBase
{
    private readonly ISender _sender;

    public CustomerAddressesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCustomerAddressesQuery(), cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerAddressCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerAddressCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;

        var result = await _sender.Send(command, cancellationToken);

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteCustomerAddressCommand { Id = id }, cancellationToken);

        return NoContent();
    }

    [HttpPut("{id:guid}/default")]
    public async Task<IActionResult> SetDefault(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new SetDefaultCustomerAddressCommand { Id = id }, cancellationToken);

        return NoContent();
    }
}