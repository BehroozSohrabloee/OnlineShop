using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Results;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.CreateProductVariant;

public sealed class CreateProductVariantHandler : IRequestHandler<CreateProductVariantCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateProductVariantHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateProductVariantCommand request, CancellationToken cancellationToken)
    {
        // 1. Find product
        var product = await _context.Products
            .FirstOrDefaultAsync(
                x => x.Id == request.ProductId,
                cancellationToken);

        if (product is null)
        {
            return Result<Guid>.Failure(
                new Error(
                    "Product.NotFound",
                    "Product was not found."));
        }

        // 2. Check SKU uniqueness
        var sku = request.SKU.Trim();

        var skuExists = await _context.ProductVariants
            .AnyAsync(
                x => x.SKU == sku,
                cancellationToken);

        if (skuExists)
        {
            return Result<Guid>.Failure(
                new Error(
                    "ProductVariant.DuplicateSKU",
                    "A variant with this SKU already exists."));
        }

        // 3. Check default variant
        if (request.IsDefault)
        {
            var defaultExists = await _context.ProductVariants
                .AnyAsync(
                    x => x.ProductId == request.ProductId && x.IsDefault,
                    cancellationToken);

            if (defaultExists)
            {
                return Result<Guid>.Failure(
                    new Error(
                        "ProductVariant.DefaultAlreadyExists",
                        "This product already has a default variant."));
            }
        }

        // 4. Create variant
        var variant = new ProductVariant
        {
            Id = Guid.NewGuid(),
            ProductId = request.ProductId,
            SKU = sku,
            Name = request.Name?.Trim(),
            Price = request.Price,
            DiscountPrice = request.DiscountPrice,
            StockQuantity = request.StockQuantity,
            IsDefault = request.IsDefault,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        // 5. Save
        _context.ProductVariants.Add(variant);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(variant.Id);
    }
}