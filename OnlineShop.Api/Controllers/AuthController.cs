using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Features.Authentication.Login;
using OnlineShop.Application.Features.Authentication.Refresh;
using OnlineShop.Application.Features.Authentication.RegisterCustomer;

namespace OnlineShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ISender _sender;

    public AuthController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
    {
        command.IpAddress = HttpContext.Connection.RemoteIpAddress?
            .ToString();

        var result = await _sender.Send(
            command,
            cancellationToken);

        if (result is null)
        {
            return Unauthorized(new
            {
                message = "Invalid username or password."
            });
        }

        return Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshCommand command, CancellationToken cancellationToken)
    {
        command.IpAddress = HttpContext.Connection.RemoteIpAddress?
            .ToString();

        var result = await _sender.Send(
            command,
            cancellationToken);

        if (result is null)
        {
            return Unauthorized(new
            {
                message = "Invalid or expired refresh token."
            });
        }

        return Ok(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCustomerCommand command, CancellationToken cancellationToken)
    {
        command.IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

        var result = await _sender.Send(command, cancellationToken);

        if (result is null)
        {
            return Conflict(new
            {
                message = "این شماره موبایل قبلاً ثبت شده است."
            });
        }

        return Ok(result);
    }
}