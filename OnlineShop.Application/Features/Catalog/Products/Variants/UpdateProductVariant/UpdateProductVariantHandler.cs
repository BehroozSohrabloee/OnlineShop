using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.UpdateProductVariant;

public sealed class UpdateProductVariantHandler : IRequestHandler<UpdateProductVariantCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductVariantHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(UpdateProductVariantCommand request, CancellationToken cancellationToken)
    {
        // 1. Find variant belonging to the product
        var variant = await _context.ProductVariants
            .FirstOrDefaultAsync(
                x => x.Id == request.VariantId &&
                     x.ProductId == request.ProductId,
                cancellationToken);

        if (variant is null)
        {
            return Result<Guid>.Failure(
                new Error(
                    "ProductVariant.NotFound",
                    "Product variant was not found."));
        }

        // 2. Check SKU uniqueness
        var sku = request.SKU.Trim();

        var skuExists = await _context.ProductVariants
            .AnyAsync(
                x => x.Id != request.VariantId &&
                     x.SKU == sku,
                cancellationToken);

        if (skuExists)
        {
            return Result<Guid>.Failure(
                new Error(
                    "ProductVariant.DuplicateSKU",
                    "A variant with this SKU already exists."));
        }

        // 3. Update variant
        variant.SKU = sku;
        variant.Name = request.Name?.Trim();
        variant.Price = request.Price;
        variant.DiscountPrice = request.DiscountPrice;
        variant.StockQuantity = request.StockQuantity;
        variant.IsActive = request.IsActive;

        // 4. Save changes
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(variant.Id);
    }
}