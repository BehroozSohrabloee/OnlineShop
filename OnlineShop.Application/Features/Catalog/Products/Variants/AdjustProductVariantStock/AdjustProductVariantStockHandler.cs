using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.AdjustProductVariantStock;

public sealed class AdjustProductVariantStockHandler
    : IRequestHandler<AdjustProductVariantStockCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public AdjustProductVariantStockHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<int>> Handle(
        AdjustProductVariantStockCommand request,
        CancellationToken cancellationToken)
    {
        var variant = await _context.ProductVariants
            .FirstOrDefaultAsync(
                x => x.Id == request.VariantId &&
                     x.ProductId == request.ProductId,
                cancellationToken);

        if (variant is null)
        {
            return Result<int>.Failure(
                new Error(
                    "ProductVariant.NotFound",
                    "Product variant was not found."));
        }

        if (request.Operation == "Increase")
        {
            // جلوگیری از سرریز عدد صحیح
            if (request.Quantity > int.MaxValue - variant.StockQuantity)
            {
                return Result<int>.Failure(
                    new Error(
                        "ProductVariant.StockOverflow",
                        "Stock quantity exceeds the maximum allowed value."));
            }

            variant.StockQuantity += request.Quantity;
        }
        else
        {
            // جلوگیری از منفی شدن موجودی
            if (request.Quantity > variant.StockQuantity)
            {
                return Result<int>.Failure(
                    new Error(
                        "ProductVariant.InsufficientStock",
                        "Insufficient stock quantity."));
            }

            variant.StockQuantity -= request.Quantity;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(variant.StockQuantity);
    }
}