using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Features.Payments.InitiatePayment;
using OnlineShop.Application.Features.Payments.VerifyPayment;

namespace OnlineShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IConfiguration _configuration;

    public PaymentsController(ISender sender, IConfiguration configuration)
    {
        _sender = sender;
        _configuration = configuration;
    }

    [HttpPost("orders/{orderId:guid}/initiate")]
    [ProducesResponseType(typeof(InitiatePaymentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<InitiatePaymentResponse>> Initiate(Guid orderId, CancellationToken cancellationToken)
    {
        var expirationMinutes = _configuration.GetValue<int>("Payments:ExpirationMinutes");

        if (expirationMinutes <= 0)
        {
            throw new InvalidOperationException("Payments:ExpirationMinutes must be greater than zero.");
        }

        var callbackUrl = _configuration["Payments:CallbackUrl"];

        if (string.IsNullOrWhiteSpace(callbackUrl))
        {
            throw new InvalidOperationException(
                "Payments:CallbackUrl is not configured.");
        }

        var command = new InitiatePaymentCommand
        {
            OrderId = orderId,
            CallbackUrl = callbackUrl,
            ExpirationMinutes = expirationMinutes
        };

        var response = await _sender.Send(
            command,
            cancellationToken);

        return Ok(response);
    }

    [HttpGet("callback")]
    [ProducesResponseType(typeof(VerifyPaymentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<VerifyPaymentResponse>> Callback([FromQuery] string authority, [FromQuery] string? transactionId, CancellationToken cancellationToken)
    {
        var command = new VerifyPaymentCommand
        {
            Authority = authority,
            TransactionId = transactionId
        };

        var response = await _sender.Send(
            command,
            cancellationToken);

        return Ok(response);
    }
}