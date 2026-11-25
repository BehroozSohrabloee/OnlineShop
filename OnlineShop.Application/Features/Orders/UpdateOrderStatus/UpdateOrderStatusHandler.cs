using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Exceptions;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Orders.UpdateOrderStatus;

public class UpdateOrderStatusHandler : IRequestHandler<UpdateOrderStatusCommand, UpdateOrderStatusResponse>
{
    private readonly IApplicationDbContext _context;

    public UpdateOrderStatusHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UpdateOrderStatusResponse> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var order = await _context.Orders
                .Include(x => x.Items)
                .FirstOrDefaultAsync(
                    x => x.Id == request.OrderId,
                    cancellationToken);

            if (order == null)
            {
                throw new NotFoundException(
                    $"Order with ID '{request.OrderId}' was not found.");
            }

            var previousStatus = order.Status;

            if (previousStatus == request.NewStatus)
            {
                throw new ConflictException(
                    "The order already has the requested status.");
            }

            if (!IsTransitionAllowed(
                    previousStatus,
                    request.NewStatus))
            {
                throw new ConflictException(
                    $"Changing order status from '{previousStatus}' " +
                    $"to '{request.NewStatus}' is not allowed.");
            }

            if (request.NewStatus == OrderStatus.Cancelled)
            {
                await RestoreStockAsync(
                    order.Items,
                    cancellationToken);
            }

            order.Status = request.NewStatus;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return new UpdateOrderStatusResponse
            {
                OrderId = order.Id,
                OrderNumber = order.OrderNumber,
                PreviousStatus = previousStatus,
                CurrentStatus = order.Status,
                UpdatedAt = order.UpdatedAt.Value
            };
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static bool IsTransitionAllowed(OrderStatus currentStatus, OrderStatus newStatus)
    {
        return currentStatus switch
        {
            OrderStatus.Pending =>
                newStatus == OrderStatus.AwaitingPayment ||
                newStatus == OrderStatus.Cancelled,

            OrderStatus.AwaitingPayment =>
                newStatus == OrderStatus.Cancelled,

            OrderStatus.Paid =>
                newStatus == OrderStatus.Processing,

            OrderStatus.Processing =>
                newStatus == OrderStatus.Shipped,

            OrderStatus.Shipped =>
                newStatus == OrderStatus.Delivered,

            _ => false
        };
    }

    private async Task RestoreStockAsync(IEnumerable<OrderItem> orderItems, CancellationToken cancellationToken)
    {
        foreach (var item in orderItems)
        {
            var affectedRows = await _context.ProductVariants
                .Where(x => x.Id == item.ProductVariantId)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        x => x.StockQuantity,
                        x => x.StockQuantity + item.Quantity),
                    cancellationToken);

            if (affectedRows == 0)
            {
                throw new NotFoundException(
                    $"Product variant '{item.ProductVariantId}' " +
                    "was not found while restoring stock.");
            }
        }
    }
}