using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;
using OnlineShop.Application.Features.Catalog.Products.Variants.GetProductVariants;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.SearchProductVariants;

public sealed class SearchProductVariantsQueryHandler : IRequestHandler<SearchProductVariantsQuery, Result<PagedResultWithMore<ProductVariantDto>>>
{
    private readonly IApplicationDbContext _context;

    public SearchProductVariantsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<PagedResultWithMore<ProductVariantDto>>> Handle(SearchProductVariantsQuery request, CancellationToken cancellationToken)
    {
        var productExists = await _context.Products
            .AnyAsync(
                x => x.Id == request.ProductId,
                cancellationToken);

        if (!productExists)
        {
            return Result<PagedResultWithMore<ProductVariantDto>>.Failure(
                Error.NotFound(
                    "Product.NotFound",
                    "Product was not found."));
        }

        var query = _context.ProductVariants
            .AsNoTracking()
            .Where(x => x.ProductId == request.ProductId);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.Trim();

            query = query.Where(x =>
                x.SKU.Contains(searchTerm) ||
                x.Name.Contains(searchTerm));
        }

        if (request.IsActive.HasValue)
        {
            query = query.Where(x =>
                x.IsActive == request.IsActive.Value);
        }

        if (request.InStock.HasValue)
        {
            query = request.InStock.Value
                ? query.Where(x => x.StockQuantity > 0)
                : query.Where(x => x.StockQuantity == 0);
        }

        if (request.MinPrice.HasValue)
        {
            query = query.Where(x =>
                x.Price >= request.MinPrice.Value);
        }

        if (request.MaxPrice.HasValue)
        {
            query = query.Where(x =>
                x.Price <= request.MaxPrice.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.IsDefault)
            .ThenBy(x => x.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new ProductVariantDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                SKU = x.SKU,
                Name = x.Name,
                Price = x.Price,
                DiscountPrice = x.DiscountPrice,
                StockQuantity = x.StockQuantity,
                IsDefault = x.IsDefault,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var result = new PagedResultWithMore<ProductVariantDto>
        {
            Items = items,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };

        return Result<PagedResultWithMore<ProductVariantDto>>.Success(result);
    }
}