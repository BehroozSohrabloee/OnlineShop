using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Exceptions;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models.Payments;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Payments.InitiatePayment;

public class InitiatePaymentHandler : IRequestHandler<InitiatePaymentCommand, InitiatePaymentResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IPaymentGateway _paymentGateway;

    public InitiatePaymentHandler(IApplicationDbContext context, IPaymentGateway paymentGateway)
    {
        _context = context;
        _paymentGateway = paymentGateway;
    }

    public async Task<InitiatePaymentResponse> Handle(InitiatePaymentCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(
                x => x.Id == request.OrderId,
                cancellationToken);

        if (order == null)
        {
            throw new NotFoundException(
                $"Order with ID '{request.OrderId}' was not found.");
        }

        if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.AwaitingPayment)
        {
            throw new ConflictException(
                "Payment can only be initiated for pending orders.");
        }

        var hasActivePayment = await _context.Payments
            .AnyAsync(
                x => x.OrderId == order.Id &&
                     (x.Status == PaymentStatus.Pending ||
                      x.Status == PaymentStatus.Processing),
                cancellationToken);

        if (hasActivePayment)
        {
            throw new ConflictException(
                "An active payment already exists for this order.");
        }

        if (order.PayableAmount <= 0)
        {
            throw new ConflictException(
                "The order payable amount must be greater than zero.");
        }

        // ابتدا رکورد پرداخت را ذخیره می‌کنیم.
        // ارتباط با درگاه نباید داخل تراکنش دیتابیس انجام شود.
        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            Amount = order.PayableAmount,
            Status = PaymentStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.Payments.Add(payment);

        await _context.SaveChangesAsync(cancellationToken);

        PaymentRequestResult gatewayResult;

        try
        {
            gatewayResult = await _paymentGateway.RequestPaymentAsync(
                new PaymentRequest
                {
                    PaymentId = payment.Id,
                    OrderId = order.Id,
                    OrderNumber = order.OrderNumber,
                    Amount = payment.Amount,
                    Description = $"Payment for order {order.OrderNumber}",
                    CallbackUrl = request.CallbackUrl,
                    Mobile = order.Mobile
                });
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            payment.Status = PaymentStatus.Failed;
            payment.FailureReason = "Payment gateway request failed.";

            await _context.SaveChangesAsync(CancellationToken.None);

            throw;
        }

        if (!gatewayResult.IsSuccess)
        {
            payment.Status = PaymentStatus.Failed;
            payment.FailureReason = gatewayResult.ErrorMessage;

            await _context.SaveChangesAsync(cancellationToken);

            return new InitiatePaymentResponse
            {
                PaymentId = payment.Id,
                OrderId = order.Id,
                OrderNumber = order.OrderNumber,
                Amount = payment.Amount,
                Status = payment.Status,
                IsSuccess = false,
                ErrorMessage = gatewayResult.ErrorMessage
            };
        }

        //payment.Status = PaymentStatus.Processing;
        //payment.Authority = gatewayResult.Authority;

        //order.Status = OrderStatus.AwaitingPayment;
        //order.UpdatedAt = DateTime.UtcNow;


        payment.Status = PaymentStatus.Processing;
        payment.Authority = gatewayResult.Authority;

        var now = DateTime.UtcNow;

        order.Status = OrderStatus.AwaitingPayment;
        order.UpdatedAt = now;
        order.PaymentExpiresAt = now.AddMinutes(request.ExpirationMinutes);

        await _context.SaveChangesAsync(cancellationToken);

        return new InitiatePaymentResponse
        {
            PaymentId = payment.Id,
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            Amount = payment.Amount,
            Status = payment.Status,
            IsSuccess = true,
            PaymentUrl = gatewayResult.PaymentUrl
        };
    }
}