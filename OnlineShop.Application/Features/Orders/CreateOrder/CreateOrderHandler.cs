
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Exceptions;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Orders.CreateOrder;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, CreateOrderResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateOrderHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CreateOrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException("کاربر احراز هویت نشده است.");


        // 1. Check whether an order already exists
        // for this idempotency key.
        var existingOrder = await _context.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(
                x => x.IdempotencyKey == request.IdempotencyKey && x.UserId == userId,
                cancellationToken);

        if (existingOrder != null)
        {
            return MapToResponse(existingOrder);
        }

        // 2. Begin database transaction
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            // 3. Get cart with items and product information
                     var cart = await _context.Carts
             .Include(x => x.Items)
                 .ThenInclude(x => x.ProductVariant)
                     .ThenInclude(x => x.Product)
             .FirstOrDefaultAsync(
                 x => x.Id == request.CartId &&
                      x.UserId == userId,
                 cancellationToken);

            // 4. Validate cart
            if (cart == null)
            {
                throw new NotFoundException(
                    "Shopping cart was not found.");
            }

            if (cart.Items.Count == 0)
            {
                throw new ConflictException(
                    "Cannot create an order from an empty cart.");
            }

            // 5. Initialize order
            var now = DateTime.UtcNow;

            var orderSuffix = Guid.NewGuid()
                .ToString("N")[..8]
                .ToUpperInvariant();

            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = userId,

                OrderNumber =
                    $"ORD-{now:yyyyMMdd}-{orderSuffix}",

                IdempotencyKey = request.IdempotencyKey,

                // Customer Information
                CustomerName = request.CustomerName.Trim(),
                Mobile = request.Mobile.Trim(),

                // Shipping Information
                ShippingAddress =
                    request.ShippingAddress.Trim(),

                PostalCode = request.PostalCode?.Trim(),

                // Order Status
                Status = OrderStatus.Pending,

                CreatedAt = now,

                // Financial Information
                TotalAmount = 0,
                DiscountAmount = 0,
                ShippingCost = 0,
                PayableAmount = 0
            };

            decimal totalAmount = 0;
            decimal discountAmount = 0;
            decimal shippingCost = 0;

            // 6. Process cart items
            foreach (var cartItem in cart.Items)
            {
                var variant = cartItem.ProductVariant;
                var product = variant.Product;

                // Validate quantity
                if (cartItem.Quantity <= 0)
                {
                    throw new ConflictException(
                        $"Invalid quantity for product variant: {variant.Id}");
                }

                // Validate product status
                if (!product.IsActive)
                {
                    throw new ConflictException(
                        $"Product '{product.Name}' is not active.");
                }

                // Validate variant status
                if (!variant.IsActive)
                {
                    throw new ConflictException(
                        $"Product variant '{variant.SKU}' is not active.");
                }

                // Validate original price
                if (variant.Price <= 0)
                {
                    throw new ConflictException(
                        $"Invalid price for product variant '{variant.SKU}'.");
                }

                // Validate discount price
                if (variant.DiscountPrice.HasValue &&
                    (variant.DiscountPrice.Value <= 0 ||
                     variant.DiscountPrice.Value >= variant.Price))
                {
                    throw new ConflictException(
                        $"Invalid discount price for product variant '{variant.SKU}'.");
                }

                // 7. Atomically decrease stock
                var affectedRows = await _context.ProductVariants
                        .Where(x =>
                            x.Id == variant.Id &&
                            x.IsActive &&
                            x.Product.IsActive &&
                            x.StockQuantity >= cartItem.Quantity)
                        .ExecuteUpdateAsync(
                            setters => setters.SetProperty(
                                x => x.StockQuantity,
                                x => x.StockQuantity - cartItem.Quantity),
                            cancellationToken);

                if (affectedRows == 0)
                {
                    throw new ConflictException(
                        $"Product '{product.Name}' is no longer available in the requested quantity.");
                }

                // 8. Calculate prices
                var unitPrice = variant.Price;

                var finalUnitPrice =
                    variant.DiscountPrice ?? variant.Price;

                var itemDiscount =
                    (unitPrice - finalUnitPrice) *
                    cartItem.Quantity;

                var itemTotalPrice =
                    finalUnitPrice * cartItem.Quantity;

                totalAmount +=
                    unitPrice * cartItem.Quantity;

                discountAmount += itemDiscount;

                // 9. Create order item snapshot
                var orderItem = new OrderItem
                {
                    Id = Guid.NewGuid(),

                    OrderId = order.Id,
                    ProductVariantId = variant.Id,

                    ProductName = product.Name,
                    VariantName = variant.Name ?? variant.SKU,
                    SKU = variant.SKU,

                    UnitPrice = unitPrice,
                    DiscountPrice = variant.DiscountPrice,

                    Quantity = cartItem.Quantity,
                    TotalPrice = itemTotalPrice
                };

                order.Items.Add(orderItem);
            }

            // 10. Calculate final order amounts
            order.TotalAmount = totalAmount;
            order.DiscountAmount = discountAmount;
            order.ShippingCost = shippingCost;

            order.PayableAmount =
                totalAmount - discountAmount + shippingCost;

            // 11. Add order and order items
            await _context.Orders.AddAsync(
                order,
                cancellationToken);

            // 12. Remove cart items
            _context.CartItems.RemoveRange(cart.Items);

            cart.UpdatedAt = DateTime.UtcNow;

            // 13. Save all changes
            await _context.SaveChangesAsync(
                cancellationToken);

            // 14. Commit transaction
            await transaction.CommitAsync(
                cancellationToken);

            // 15. Return response
            return MapToResponse(order);
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync(
                CancellationToken.None);

            // Another concurrent request may have created
            // an order using the same idempotency key.
            var concurrentOrder = await _context.Orders
                .AsNoTracking()
                .Include(x => x.Items)
                .FirstOrDefaultAsync(
                    x => x.IdempotencyKey == request.IdempotencyKey && x.UserId == userId,
                    cancellationToken);

            if (concurrentOrder != null)
            {
                return MapToResponse(concurrentOrder);
            }

            throw;
        }
        catch
        {
            await transaction.RollbackAsync(
                CancellationToken.None);

            throw;
        }
    }

    // Maps Order entity to response DTO
    private static CreateOrderResponse MapToResponse(Order order)
    {
        return new CreateOrderResponse
        {
            OrderId = order.Id, 
            OrderNumber = order.OrderNumber,
            Status = order.Status,

            CustomerName = order.CustomerName,
            Mobile = order.Mobile,
            ShippingAddress = order.ShippingAddress,
            PostalCode = order.PostalCode,

            TotalAmount = order.TotalAmount,
            DiscountAmount = order.DiscountAmount,
            ShippingCost = order.ShippingCost,
            PayableAmount = order.PayableAmount,

            CreatedAt = order.CreatedAt,

            Items = order.Items.Select(item =>
                new CreateOrderItemResponse
                {
                    ProductVariantId =
                        item.ProductVariantId,

                    ProductName = item.ProductName,
                    VariantName = item.VariantName,
                    SKU = item.SKU,

                    UnitPrice = item.UnitPrice,
                    DiscountPrice = item.DiscountPrice,

                    FinalUnitPrice =
                        item.DiscountPrice ?? item.UnitPrice,

                    Quantity = item.Quantity,
                    TotalPrice = item.TotalPrice
                }).ToList()
        };
    }
}
