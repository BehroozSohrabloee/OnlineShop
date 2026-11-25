using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Orders.ExpireOrders;

public class ExpireOrdersHandler : IRequestHandler<ExpireOrdersCommand, int>
{
    private readonly IApplicationDbContext _context;

    public ExpireOrdersHandler(IApplicationDbContext context)
    {
        _context = context;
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
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    cancellationToken);

            try
            {
                // ابتدا وضعیت سفارش را به‌صورت شرطی تغییر می‌دهیم.
                // فقط یک پردازش می‌تواند این سفارش را منقضی کند.
                var affectedOrders = await _context.Orders
                    .Where(x =>
                        x.Id == orderId &&
                        x.Status == OrderStatus.AwaitingPayment &&
                        x.PaymentExpiresAt != null &&
                        x.PaymentExpiresAt <= now)
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(
                                x => x.Status,
                                OrderStatus.Cancelled)
                            .SetProperty(
                                x => x.UpdatedAt,
                                now),
                        cancellationToken);

                if (affectedOrders == 0)
                {
                    await transaction.CommitAsync(cancellationToken);
                    continue;
                }

                var orderItems = await _context.OrderItems
                    .AsNoTracking()
                    .Where(x => x.OrderId == orderId)
                    .ToListAsync(cancellationToken);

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

                // لغو پرداخت‌های هنوز فعال
                await _context.Payments
                    .Where(x =>
                        x.OrderId == orderId &&
                        (x.Status == PaymentStatus.Pending ||
                         x.Status == PaymentStatus.Processing))
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(
                                x => x.Status,
                                PaymentStatus.Cancelled)
                            .SetProperty(
                                x => x.FailureReason,
                                "Payment expired."),
                        cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                expiredCount++;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        return expiredCount;
    }
}