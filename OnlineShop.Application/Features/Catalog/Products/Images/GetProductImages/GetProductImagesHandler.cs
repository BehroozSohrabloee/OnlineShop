using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Images.GetProductImages;

public sealed class GetProductImagesHandler : IRequestHandler<GetProductImagesQuery, Result<IReadOnlyCollection<ProductImageDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetProductImagesHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<IReadOnlyCollection<ProductImageDto>>> Handle(
        GetProductImagesQuery request,
        CancellationToken cancellationToken)
    {
        var productExists = await _context.Products
            .AnyAsync(
                x => x.Id == request.ProductId,
                cancellationToken);

        if (!productExists)
        {
            return Result<IReadOnlyCollection<ProductImageDto>>.Failure(
                new Error("Product.NotFound", "Product was not found."));
        }

        if (request.ProductVariantId.HasValue)
        {
            var variantExists = await _context.ProductVariants
                .AnyAsync(
                    x => x.Id == request.ProductVariantId.Value &&
                         x.ProductId == request.ProductId,
                    cancellationToken);

            if (!variantExists)
            {
                return Result<IReadOnlyCollection<ProductImageDto>>.Failure(
                    new Error(
                        "ProductVariant.NotFound",
                        "Product variant was not found."));
            }
        }

        var query = _context.ProductImages
            .AsNoTracking()
            .Where(x => x.ProductId == request.ProductId);

        if (request.ProductVariantId.HasValue)
        {
            query = query.Where(
                x => x.ProductVariantId == request.ProductVariantId.Value);
        }

        var images = await query
            .OrderByDescending(x => x.IsPrimary)
            .ThenBy(x => x.DisplayOrder)
            .Select(x => new ProductImageDto(
                x.Id,
                x.ProductId,
                x.ProductVariantId,
                x.ImageUrl,
                x.AltText,
                x.IsPrimary,
                x.DisplayOrder,
                x.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyCollection<ProductImageDto>>.Success(images);
    }
}