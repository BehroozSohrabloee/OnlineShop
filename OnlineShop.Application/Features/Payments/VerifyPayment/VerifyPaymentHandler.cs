
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Exceptions;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models.Payments;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Payments.VerifyPayment;

public class VerifyPaymentHandler
    : IRequestHandler<VerifyPaymentCommand, VerifyPaymentResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IPaymentGateway _paymentGateway;

    public VerifyPaymentHandler(
        IApplicationDbContext context,
        IPaymentGateway paymentGateway)
    {
        _context = context;
        _paymentGateway = paymentGateway;
    }

    public async Task<VerifyPaymentResponse> Handle(
        VerifyPaymentCommand request,
        CancellationToken cancellationToken)
    {
        // مرحله اول: پیدا کردن پرداخت با Authority
        var existingPayment = await _context.Payments
            .AsNoTracking()
            .Include(x => x.Order)
            .FirstOrDefaultAsync(
                x => x.Authority == request.Authority,
                cancellationToken);

        if (existingPayment == null)
        {
            throw new NotFoundException(
                "Payment with the specified authority was not found.");
        }

        // اگر پرداخت قبلاً موفق شده باشد، همان نتیجه را برمی‌گردانیم.
        if (existingPayment.Status == PaymentStatus.Successful)
        {
            return MapToResponse(
                existingPayment,
                true,
                null);
        }

        if (existingPayment.Status != PaymentStatus.Processing)
        {
            throw new ConflictException(
                "Only processing payments can be verified.");
        }

        var now = DateTime.UtcNow;

        // سفارش باید همچنان در انتظار پرداخت باشد.
        if (existingPayment.Order.Status != OrderStatus.AwaitingPayment)
        {
            throw new ConflictException(
                "The order is not awaiting payment.");
        }

        // بررسی انقضای سفارش قبل از استعلام درگاه
        if (existingPayment.Order.PaymentExpiresAt == null ||
            existingPayment.Order.PaymentExpiresAt <= now)
        {
            throw new ConflictException(
                "The payment session has expired.");
        }

        // مرحله دوم: استعلام سمت سرور از درگاه
        // TransactionId ورودی Callback قابل اعتماد نیست.
        // درگاه باید با Authority وضعیت تراکنش را استعلام کند.
        var gatewayResult = await _paymentGateway.VerifyPaymentAsync(
            new PaymentVerificationRequest
            {
                PaymentId = existingPayment.Id,
                Authority = existingPayment.Authority!
            },
            cancellationToken);

        // ارتباط با درگاه تمام شده است.
        // حالا تغییرات دیتابیس را در یک Transaction انجام می‌دهیم.
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        try
        {
            var payment = await _context.Payments
                .Include(x => x.Order)
                .FirstOrDefaultAsync(
                    x => x.Id == existingPayment.Id,
                    cancellationToken);

            if (payment == null)
            {
                throw new NotFoundException(
                    "Payment was not found.");
            }

            // جلوگیری از پردازش مجدد Callback هم‌زمان
            if (payment.Status == PaymentStatus.Successful)
            {
                await transaction.CommitAsync(cancellationToken);

                return MapToResponse(
                    payment,
                    true,
                    null);
            }

            if (payment.Status != PaymentStatus.Processing)
            {
                throw new ConflictException(
                    "Payment status has changed and cannot be verified.");
            }

            // بررسی مجدد وضعیت سفارش داخل Transaction
            if (payment.Order.Status != OrderStatus.AwaitingPayment)
            {
                throw new ConflictException(
                    "The order is no longer awaiting payment.");
            }

            now = DateTime.UtcNow;

            // بررسی مجدد انقضا؛ ممکن است هنگام استعلام درگاه
            // زمان پرداخت تمام شده باشد.
            if (payment.Order.PaymentExpiresAt == null ||
                payment.Order.PaymentExpiresAt <= now)
            {
                throw new ConflictException(
                    "The payment session has expired.");
            }

            // اگر درگاه پرداخت را ناموفق اعلام کند
            if (!gatewayResult.IsSuccess)
            {
                payment.Status = PaymentStatus.Failed;
                payment.FailureReason =
                    gatewayResult.ErrorMessage ?? "Payment verification failed.";

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return MapToResponse(
                    payment,
                    false,
                    payment.FailureReason);
            }

            // بررسی مبلغ تأییدشده توسط درگاه
            if (!gatewayResult.VerifiedAmount.HasValue ||
                gatewayResult.VerifiedAmount.Value != payment.Amount)
            {
                payment.Status = PaymentStatus.Failed;
                payment.FailureReason =
                    "Verified payment amount does not match the expected amount.";

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return MapToResponse(
                    payment,
                    false,
                    payment.FailureReason);
            }

            // اطلاعات تراکنش باید از پاسخ معتبر درگاه دریافت شده باشند.
            if (string.IsNullOrWhiteSpace(gatewayResult.TransactionId) ||
                string.IsNullOrWhiteSpace(gatewayResult.ReferenceId))
            {
                payment.Status = PaymentStatus.Failed;
                payment.FailureReason =
                    "Gateway verification response is incomplete.";

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return MapToResponse(
                    payment,
                    false,
                    payment.FailureReason);
            }

            // ثبت نتیجه موفق پرداخت
            payment.Status = PaymentStatus.Successful;
            payment.TransactionId = gatewayResult.TransactionId;
            payment.GatewayReferenceId = gatewayResult.ReferenceId;
            payment.PaidAt = now;
            payment.FailureReason = null;

            payment.Order.Status = OrderStatus.Paid;
            payment.Order.UpdatedAt = now;

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return MapToResponse(
                payment,
                true,
                null);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static VerifyPaymentResponse MapToResponse(
        Payment payment,
        bool isSuccess,
        string? errorMessage)
    {
        return new VerifyPaymentResponse
        {
            PaymentId = payment.Id,
            OrderId = payment.OrderId,
            OrderNumber = payment.Order.OrderNumber,
            Amount = payment.Amount,
            PaymentStatus = payment.Status,
            OrderStatus = payment.Order.Status,
            IsSuccess = isSuccess,
            TransactionId = payment.TransactionId,
            ReferenceId = payment.GatewayReferenceId,
            ErrorMessage = errorMessage
        };
    }
}
