using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.GetProducts;

public sealed class GetProductsHandler : IRequestHandler<GetProductsQuery, Result<PagedResult<ProductListItemDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetProductsHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<PagedResult<ProductListItemDto>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Products
            .AsNoTracking()
            .AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var search = request.SearchTerm.Trim();

            query = query.Where(x =>
                x.Name.Contains(search) ||
                x.Slug.Contains(search));
        }

        // Category filter
        if (request.CategoryId.HasValue)
        {
            query = query.Where(x =>
                x.CategoryId == request.CategoryId.Value);
        }

        // Active filter
        if (request.IsActive.HasValue)
        {
            query = query.Where(x =>
                x.IsActive == request.IsActive.Value);
        }

        // Total count before pagination
        var totalCount = await query.CountAsync(cancellationToken);

        // Sorting
        query = request.SortBy.ToLower() switch
        {
            "name" => request.SortDescending
                ? query.OrderByDescending(x => x.Name)
                : query.OrderBy(x => x.Name),

            "price" => request.SortDescending
                ? query.OrderByDescending(
                    x => x.Variants
                        .Where(v => v.IsDefault)
                        .Select(v => (decimal?)v.Price)
                        .FirstOrDefault())
                : query.OrderBy(
                    x => x.Variants
                        .Where(v => v.IsDefault)
                        .Select(v => (decimal?)v.Price)
                        .FirstOrDefault()),

            _ => request.SortDescending
                ? query.OrderByDescending(x => x.CreatedAt)
                : query.OrderBy(x => x.CreatedAt)
        };

        // Pagination and projection
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new ProductListItemDto(
                x.Id,
                x.Name,
                x.Slug,
                x.ShortDescription,
                x.Category.Name,
                x.IsActive,
                x.IsFeatured,
                x.CreatedAt,

                x.Variants
                    .Where(v => v.IsDefault)
                    .Select(v => (Guid?)v.Id)
                    .FirstOrDefault(),

                x.Variants
                    .Where(v => v.IsDefault)
                    .Select(v => v.SKU)
                    .FirstOrDefault(),

                x.Variants
                    .Where(v => v.IsDefault)
                    .Select(v => (decimal?)v.Price)
                    .FirstOrDefault(),

                x.Variants
                    .Where(v => v.IsDefault)
                    .Select(v => v.DiscountPrice)
                    .FirstOrDefault(),

                x.Variants
                    .Where(v => v.IsDefault)
                    .Select(v => (int?)v.StockQuantity)
                    .FirstOrDefault(),

                x.Variants
    .Where(v => v.IsDefault)
    .SelectMany(v => v.Images)
    .Where(i => i.IsPrimary)
    .Select(i => i.ImageUrl)
    .FirstOrDefault()
    ??
    x.Images
        .Where(i =>
            i.ProductVariantId == null &&
            i.IsPrimary)
        .Select(i => i.ImageUrl)
        .FirstOrDefault()

            //x.Images
            //    .Where(i =>
            //        i.ProductVariantId == null &&
            //        i.IsPrimary)
            //    .Select(i => i.ImageUrl)
            //    .FirstOrDefault()
            ))
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(
            totalCount / (double)request.PageSize);

        var result = new PagedResult<ProductListItemDto>(
            items,
            request.PageNumber,
            request.PageSize,
            totalCount,
            totalPages
        );

        return Result<PagedResult<ProductListItemDto>>
            .Success(result);
    }
}
