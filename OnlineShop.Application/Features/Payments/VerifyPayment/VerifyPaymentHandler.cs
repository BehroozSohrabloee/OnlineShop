using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Exceptions;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models.Payments;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Payments.VerifyPayment;

public class VerifyPaymentHandler : IRequestHandler<VerifyPaymentCommand, VerifyPaymentResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IPaymentGateway _paymentGateway;

    public VerifyPaymentHandler(IApplicationDbContext context, IPaymentGateway paymentGateway)
    {
        _context = context;
        _paymentGateway = paymentGateway;
    }

    public async Task<VerifyPaymentResponse> Handle(VerifyPaymentCommand request, CancellationToken cancellationToken)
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

        // اگر قبلاً پرداخت تأیید شده باشد، همان نتیجه را برمی‌گردانیم.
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

        if (existingPayment.Order.Status != OrderStatus.AwaitingPayment)
        {
            throw new ConflictException(
                "The order is not awaiting payment.");
        }

        // مرحله دوم: استعلام مستقیم از درگاه
        // اگر ارتباط با درگاه خطا بدهد، وضعیت Processing حفظ می‌شود؛
        // زیرا نتیجه واقعی تراکنش هنوز مشخص نیست.
        var gatewayResult = await _paymentGateway.VerifyPaymentAsync(
            new PaymentVerificationRequest
            {
                PaymentId = existingPayment.Id,
                Authority = request.Authority,
                TransactionId = request.TransactionId
            },
            cancellationToken);

        // ارتباط با درگاه تمام شده است.
        // حالا فقط تغییرات دیتابیس را در یک Transaction انجام می‌دهیم.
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

            // جلوگیری از تغییر نتیجه یک پرداختی که درخواست هم‌زمان
            // دیگری قبلاً آن را تأیید کرده است.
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

            if (!gatewayResult.IsSuccess)
            {
                payment.Status = PaymentStatus.Failed;
                payment.FailureReason = gatewayResult.ErrorMessage;

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return MapToResponse(
                    payment,
                    false,
                    gatewayResult.ErrorMessage);
            }

            // ثبت نتیجه موفق پرداخت
            payment.Status = PaymentStatus.Successful;
            payment.TransactionId = gatewayResult.TransactionId;
            payment.GatewayReferenceId = gatewayResult.ReferenceId;
            payment.PaidAt = DateTime.UtcNow;

            payment.Order.Status = OrderStatus.Paid;
            payment.Order.UpdatedAt = DateTime.UtcNow;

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

    private static VerifyPaymentResponse MapToResponse(Payment payment, bool isSuccess, string? errorMessage)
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