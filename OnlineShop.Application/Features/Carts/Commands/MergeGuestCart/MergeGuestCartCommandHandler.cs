
using System.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.Carts.Commands.MergeGuestCart;

public class MergeGuestCartCommandHandler
    : IRequestHandler<MergeGuestCartCommand, MergeGuestCartResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public MergeGuestCartCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<MergeGuestCartResponse> Handle(
        MergeGuestCartCommand request,
        CancellationToken cancellationToken)
    {
        // بررسی احراز هویت
        if (!_currentUserService.IsAuthenticated ||
            !_currentUserService.UserId.HasValue)
        {
            throw new UnauthorizedAccessException(
                "User must be authenticated.");
        }

        // اعتبارسنجی شناسه سبد مهمان
        if (request.GuestCartId == Guid.Empty)
        {
            throw new ArgumentException(
                "Guest cart ID is invalid.");
        }

        var userId = _currentUserService.UserId.Value;

        // شروع تراکنش
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            // دریافت سبد مهمان به همراه آیتم‌ها و تنوع محصولات
            var guestCart = await _context.Carts
                .Include(c => c.Items)
                    .ThenInclude(i => i.ProductVariant)
                .FirstOrDefaultAsync(
                    c => c.Id == request.GuestCartId &&
                         c.UserId == null,
                    cancellationToken);

            // دریافت سبد کاربر
            var userCart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(
                    c => c.UserId == userId,
                    cancellationToken);

            // اگر سبد مهمان وجود نداشت
            if (guestCart == null)
            {
                if (userCart == null)
                {
                    userCart = new Cart
                    {
                        Id = Guid.NewGuid(),
                        UserId = userId,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _context.Carts.AddAsync(
                        userCart,
                        cancellationToken);

                    await _context.SaveChangesAsync(
                        cancellationToken);
                }

                await transaction.CommitAsync(
                    cancellationToken);

                return new MergeGuestCartResponse(
                    userCart.Id,
                    0,
                    0);
            }

            // اگر کاربر هنوز سبد خرید ندارد
            if (userCart == null)
            {
                userCart = new Cart
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.Carts.AddAsync(
                    userCart,
                    cancellationToken);
            }

            int mergedCount = 0;
            int skippedCount = 0;

            // ادغام آیتم‌های سبد مهمان در سبد کاربر
            foreach (var guestItem in guestCart.Items)
            {
                var variant = guestItem.ProductVariant;

                // بررسی فعال بودن محصول و موجودی
                if (!variant.IsActive ||
                    variant.StockQuantity <= 0)
                {
                    skippedCount++;
                    continue;
                }

                // بررسی وجود تنوع محصول در سبد کاربر
                var existingItem = userCart.Items
                    .FirstOrDefault(
                        x => x.ProductVariantId ==
                             guestItem.ProductVariantId);

                var currentQuantity =
                    existingItem?.Quantity ?? 0;

                // محدود کردن تعداد به موجودی انبار
                var finalQuantity = Math.Min(
                    currentQuantity + guestItem.Quantity,
                    variant.StockQuantity);

                // اگر امکان افزایش تعداد وجود ندارد
                if (finalQuantity <= currentQuantity)
                {
                    skippedCount++;
                    continue;
                }

                if (existingItem != null)
                {
                    // به‌روزرسانی تعداد آیتم موجود
                    existingItem.Quantity = finalQuantity;
                }
                else
                {
                    // ثبت آیتم جدید به صورت صریح در DbSet
                    var newCartItem = new CartItem
                    {
                        Id = Guid.NewGuid(),
                        CartId = userCart.Id,
                        ProductVariantId =
                            guestItem.ProductVariantId,
                        Quantity = finalQuantity,
                        AddedAt = DateTime.UtcNow
                    };

                    _context.CartItems.Add(newCartItem);
                }

                mergedCount++;
            }

            // به‌روزرسانی زمان تغییر سبد کاربر
            userCart.UpdatedAt = DateTime.UtcNow;

            // حذف سبد مهمان و آیتم‌های وابسته
            _context.Carts.Remove(guestCart);

            // ذخیره تغییرات
            await _context.SaveChangesAsync(
                cancellationToken);

            // تأیید تراکنش
            await transaction.CommitAsync(
                cancellationToken);

            return new MergeGuestCartResponse(
                userCart.Id,
                mergedCount,
                skippedCount);
        }
        catch
        {
            // بازگرداندن تراکنش در صورت بروز خطا
            await transaction.RollbackAsync(
                cancellationToken);

            throw;
        }
    }
}
