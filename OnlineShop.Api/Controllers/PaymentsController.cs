
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models.Payments;
using OnlineShop.Application.Features.Payments.InitiatePayment;
using OnlineShop.Application.Features.Payments.VerifyPayment;
using OnlineShop.Infrastructure.Payments;

namespace OnlineShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IConfiguration _configuration;

    private readonly IPaymentGateway _paymentGateway;
    private readonly IHostEnvironment _environment;

    public PaymentsController(ISender sender, IConfiguration configuration, IPaymentGateway paymentGateway, IHostEnvironment environment)
    {
        _sender = sender;
        _configuration = configuration;
        _paymentGateway = paymentGateway;
        _environment = environment;
    }

    [HttpPost("orders/{orderId:guid}/initiate")]
    [Authorize]
    [ProducesResponseType(typeof(InitiatePaymentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<InitiatePaymentResponse>> Initiate(Guid orderId, CancellationToken cancellationToken)
    {
        var expirationMinutes =
            _configuration.GetValue<int>("Payments:ExpirationMinutes");

        if (expirationMinutes <= 0)
        {
            throw new InvalidOperationException(
                "Payments:ExpirationMinutes must be greater than zero.");
        }

        var callbackUrl =
            _configuration["Payments:CallbackUrl"];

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
    public async Task<ActionResult<VerifyPaymentResponse>> Callback([FromQuery] string authority, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(authority))
        {
            return BadRequest(new
            {
                Message = "Payment authority is required."
            });
        }

        var command = new VerifyPaymentCommand
        {
            Authority = authority
        };

        var response = await _sender.Send(
            command,
            cancellationToken);

        return Ok(response);
    }

    [HttpPost("mock/complete")]
    public async Task<ActionResult<VerifyPaymentResponse>> CompleteMockPayment([FromBody] MockPaymentCompletionRequest request, CancellationToken cancellationToken)
    {
        if (!_environment.IsDevelopment() ||
            !string.Equals(
                _configuration["PaymentGateway:Provider"],
                "Mock",
                StringComparison.OrdinalIgnoreCase))
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(request.Authority))
        {
            return BadRequest("Payment authority is required.");
        }

        if (_paymentGateway is not MockPaymentGateway mockGateway)
        {
            return NotFound();
        }

        try
        {
            mockGateway.SetPaymentOutcome(
                request.Authority,
                request.IsSuccessful
            );
        }
        catch (InvalidOperationException)
        {
            return BadRequest("Mock payment authority was not found.");
        }

        var response = await _sender.Send(
            new VerifyPaymentCommand
            {
                Authority = request.Authority
            },
            cancellationToken
        );

        return Ok(response);
    }
}
