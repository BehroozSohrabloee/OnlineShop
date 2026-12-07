
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models.Payments;
using OnlineShop.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace OnlineShop.Application.Features.Orders.ExpireOrders;

public class ExpireOrdersHandler
    : IRequestHandler<ExpireOrdersCommand, int>
{
    private readonly IApplicationDbContext _context;
    private readonly IPaymentGateway _paymentGateway;
    private readonly ILogger<ExpireOrdersHandler> _logger;

    public ExpireOrdersHandler(IApplicationDbContext context, IPaymentGateway paymentGateway, ILogger<ExpireOrdersHandler> logger)
    {
        _context = context;
        _paymentGateway = paymentGateway;
        _logger = logger;
    }

    public async Task<int> Handle(ExpireOrdersCommand request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var expiredOrderIds = await _context.Orders
            .AsNoTracking()
            .Where(x =>
                x.Status == OrderStatus.AwaitingPayment &&
                x.PaymentExpiresAt != null &&
                x.PaymentExpiresAt <= now)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var expiredCount = 0;

        foreach (var orderId in expiredOrderIds)
        {
            // ابتدا پرداخت‌های فعال سفارش را دریافت می‌کنیم.
            var activePayments = await _context.Payments
                .AsNoTracking()
                .Where(x =>
                    x.OrderId == orderId &&
                    (x.Status == PaymentStatus.Pending ||
                     x.Status == PaymentStatus.Processing))
                .ToListAsync(cancellationToken);

            var paymentChecks =
                new List<(Guid PaymentId, PaymentVerificationResult Result)>();

            // استعلام وضعیت پرداخت‌ها خارج از Transaction دیتابیس
            foreach (var payment in activePayments)
            {
                if (string.IsNullOrWhiteSpace(payment.Authority))
                {
                    _logger.LogWarning(
                        "Payment {PaymentId} has no authority. Reconciliation skipped.",
                        payment.Id);

                    continue;
                }

                try
                {
                    var statusResult =
                        await _paymentGateway.GetPaymentStatusAsync(
                            new PaymentStatusRequest
                            {
                                PaymentId = payment.Id,
                                Authority = payment.Authority,
                                ExpectedAmount = payment.Amount
                            },
                            cancellationToken);

                    if (statusResult.Status == PaymentVerificationStatus.Failed)
                    {
                        paymentChecks.Add((payment.Id, statusResult));
                        continue;
                    }

                    if (statusResult.Status != PaymentVerificationStatus.Successful)
                    {
                        continue;
                    }

                    var verificationResult =
                        await _paymentGateway.VerifyPaymentAsync(
                            new PaymentVerificationRequest
                            {
                                PaymentId = payment.Id,
                                Authority = payment.Authority,
                                ExpectedAmount = payment.Amount
                            },
                            cancellationToken);

                    if (verificationResult.Status == PaymentVerificationStatus.Failed)
                    {
                        paymentChecks.Add((payment.Id, verificationResult));
                        continue;
                    }

                    if (verificationResult.Status != PaymentVerificationStatus.Successful ||
                        verificationResult.VerifiedAmount != payment.Amount ||
                        string.IsNullOrWhiteSpace(verificationResult.TransactionId) ||
                        string.IsNullOrWhiteSpace(verificationResult.ReferenceId))
                    {
                        _logger.LogWarning(
                            "Payment {PaymentId} returned an incomplete or unresolved verification result.",
                            payment.Id);

                        continue;
                    }

                    paymentChecks.Add((payment.Id, verificationResult));
                }
                catch (OperationCanceledException) when (
                    cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        ex,
                        "Gateway reconciliation failed for payment {PaymentId}. Payment remains unresolved.",
                        payment.Id);

                    continue;
                }
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    cancellationToken);

            try
            {
                var order = await _context.Orders
                    .FirstOrDefaultAsync(
                        x =>
                            x.Id == orderId &&
                            x.Status == OrderStatus.AwaitingPayment &&
                            x.PaymentExpiresAt != null &&
                            x.PaymentExpiresAt <= DateTime.UtcNow,
                        cancellationToken);

                if (order == null)
                {
                    await transaction.CommitAsync(cancellationToken);
                    continue;
                }

                // دریافت مجدد پرداخت‌ها برای جلوگیری از
                // استفاده از وضعیت قدیمی و تداخل با Callback
                var payments = await _context.Payments
                    .Where(x => x.OrderId == orderId)
                    .ToListAsync(cancellationToken);

                foreach (var check in paymentChecks)
                {
                    var payment = payments.FirstOrDefault(
                        x => x.Id == check.PaymentId);

                    if (payment == null)
                    {
                        continue;
                    }

                    // ممکن است Callback هم‌زمان پرداخت را نهایی کرده باشد.
                    if (payment.Status != PaymentStatus.Pending &&
                        payment.Status != PaymentStatus.Processing)
                    {
                        continue;
                    }

                    if (check.Result.Status ==
                        PaymentVerificationStatus.Failed)
                    {
                        payment.Status = PaymentStatus.Failed;
                        payment.FailureReason =
                            check.Result.ErrorMessage ??
                            "Payment verification failed.";

                        continue;
                    }

                    if (check.Result.Status ==
                        PaymentVerificationStatus.Successful)
                    {
                        payment.Status = PaymentStatus.Successful;
                        payment.TransactionId =
                            check.Result.TransactionId;
                        payment.GatewayReferenceId =
                            check.Result.ReferenceId;
                        payment.PaidAt = DateTime.UtcNow;
                        payment.FailureReason = null;
                    }
                }

                // اگر یکی از پرداخت‌ها موفق شده باشد،
                // سفارش باید Paid شود و موجودی نباید برگردد.
                if (payments.Any(
                    x => x.Status == PaymentStatus.Successful))
                {
                    order.Status = OrderStatus.Paid;
                    order.UpdatedAt = DateTime.UtcNow;

                    await _context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    continue;
                }

                // اگر هنوز پرداخت فعال یا بلاتکلیفی وجود دارد،
                // سفارش را لغو نمی‌کنیم.
                var hasUnresolvedPayment = payments.Any(
                    x =>
                        x.Status == PaymentStatus.Pending ||
                        x.Status == PaymentStatus.Processing);

                if (hasUnresolvedPayment)
                {
                    await _context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    continue;
                }

                // همه پرداخت‌ها تعیین تکلیف شده‌اند
                // و هیچ پرداخت موفقی وجود ندارد.
                var orderItems = await _context.OrderItems
                    .AsNoTracking()
                    .Where(x => x.OrderId == orderId)
                    .ToListAsync(cancellationToken);

                // لغو شرطی سفارش؛ فقط یک پردازش می‌تواند
                // سفارش را لغو و موجودی را بازگرداند.
                var affectedOrders = await _context.Orders
                    .Where(x =>
                        x.Id == orderId &&
                        x.Status == OrderStatus.AwaitingPayment &&
                        x.PaymentExpiresAt != null &&
                        x.PaymentExpiresAt <= DateTime.UtcNow &&
                        x.RowVersion == order.RowVersion)
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(
                                x => x.Status,
                                OrderStatus.Cancelled)
                            .SetProperty(
                                x => x.UpdatedAt,
                                DateTime.UtcNow),
                        cancellationToken);

                if (affectedOrders == 0)
                {
                    await transaction.CommitAsync(cancellationToken);
                    continue;
                }

                // بازگرداندن موجودی محصولات
                foreach (var item in orderItems)
                {
                    var affectedVariants =
                        await _context.ProductVariants
                            .Where(x => x.Id == item.ProductVariantId)
                            .ExecuteUpdateAsync(
                                setters => setters.SetProperty(
                                    x => x.StockQuantity,
                                    x => x.StockQuantity + item.Quantity),
                                cancellationToken);

                    if (affectedVariants == 0)
                    {
                        throw new InvalidOperationException(
                            $"Product variant '{item.ProductVariantId}' " +
                            "was not found while restoring stock.");
                    }
                }

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                expiredCount++;
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync(CancellationToken.None);

                // اطلاعات این سفارش ممکن است توسط Callback تغییر کرده باشد.
                // پردازش بعدی BackgroundService وضعیت جدید را بررسی می‌کند.
                throw;
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

        return expiredCount;
    }
}
