
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Exceptions;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models.Payments;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Payments.InitiatePayment;

public class InitiatePaymentHandler
    : IRequestHandler<InitiatePaymentCommand, InitiatePaymentResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IPaymentGateway _paymentGateway;
    private readonly ICurrentUserService _currentUser;

    public InitiatePaymentHandler(IApplicationDbContext context, IPaymentGateway paymentGateway, ICurrentUserService currentUser)
    {
        _context = context;
        _paymentGateway = paymentGateway;
        _currentUser = currentUser;
    }

    public async Task<InitiatePaymentResponse> Handle(InitiatePaymentCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException("کاربر احراز هویت نشده است.");

        // اعتبارسنجی تنظیمات پرداخت
        if (request.ExpirationMinutes <= 0)
        {
            throw new InvalidOperationException(
                "Payment expiration minutes must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(request.CallbackUrl))
        {
            throw new InvalidOperationException(
                "Payment callback URL is not configured.");
        }

        // دریافت سفارش
        var order = await _context.Orders
            .FirstOrDefaultAsync(
                x => x.Id == request.OrderId &&
             x.UserId == userId,
                cancellationToken);

        if (order == null)
        {
            throw new NotFoundException(
                $"Order with ID '{request.OrderId}' was not found.");
        }

        // بررسی وضعیت سفارش
        if (order.Status != OrderStatus.Pending &&
            order.Status != OrderStatus.AwaitingPayment)
        {
            throw new ConflictException(
                "Payment can only be initiated for pending orders.");
        }

        var now = DateTime.UtcNow;

        // جلوگیری از شروع مجدد پرداخت برای سفارش منقضی‌شده
        if (order.Status == OrderStatus.AwaitingPayment &&
            (order.PaymentExpiresAt == null ||
             order.PaymentExpiresAt <= now))
        {
            throw new ConflictException(
                "The order payment session has expired.");
        }

        // بررسی پرداخت فعال قبلی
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

        // بررسی مبلغ سفارش
        if (order.PayableAmount <= 0)
        {
            throw new ConflictException(
                "The order payable amount must be greater than zero.");
        }

        // ایجاد رکورد پرداخت قبل از ارتباط با درگاه
        // ارتباط خارجی نباید داخل Transaction دیتابیس باشد.
        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            Amount = order.PayableAmount,
            Status = PaymentStatus.Pending,
            CreatedAt = now
        };

        _context.Payments.Add(payment);

        await _context.SaveChangesAsync(cancellationToken);

        PaymentRequestResult gatewayResult;

        try
        {
            // درخواست ایجاد تراکنش در درگاه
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
                },
                cancellationToken);
        }
        catch (OperationCanceledException)
        {
            // ممکن است درخواست به درگاه رسیده باشد.
            // بنابراین وضعیت Pending را حفظ می‌کنیم.
            throw;
        }
        catch
        {
            // نتیجه درخواست به درگاه نامشخص است.
            // ممکن است درگاه درخواست را پذیرفته باشد.
            // پرداخت را Failed نمی‌کنیم تا امکان بررسی و تطبیق
            // وضعیت آن با درگاه وجود داشته باشد.
            throw;
        }

        // درگاه صراحتاً درخواست را نپذیرفته است.
        if (!gatewayResult.IsSuccess)
        {
            payment.Status = PaymentStatus.Failed;
            payment.FailureReason =
                gatewayResult.ErrorMessage ??
                "Payment gateway rejected the payment request.";

            await _context.SaveChangesAsync(cancellationToken);

            return new InitiatePaymentResponse
            {
                PaymentId = payment.Id,
                OrderId = order.Id,
                OrderNumber = order.OrderNumber,
                Amount = payment.Amount,
                Status = payment.Status,
                IsSuccess = false,
                ErrorMessage = payment.FailureReason
            };
        }

        // پاسخ موفق درگاه باید اطلاعات لازم برای ادامه پرداخت را داشته باشد.
        if (string.IsNullOrWhiteSpace(gatewayResult.Authority) ||
            string.IsNullOrWhiteSpace(gatewayResult.PaymentUrl))
        {
            // پاسخ ناقص است؛ چون وضعیت واقعی درخواست خارجی
            // مشخص نیست، پرداخت را Pending نگه می‌داریم.
            throw new InvalidOperationException(
                "Payment gateway returned an incomplete successful response.");
        }

        // ثبت اطلاعات پرداخت
        now = DateTime.UtcNow;

        payment.Status = PaymentStatus.Processing;
        payment.Authority = gatewayResult.Authority;

        // انتقال سفارش به وضعیت انتظار پرداخت
        order.Status = OrderStatus.AwaitingPayment;
        order.UpdatedAt = now;
        order.PaymentExpiresAt =
            now.AddMinutes(request.ExpirationMinutes);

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
