using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Categories.GetProductsByCategory;

public sealed class GetProductsByCategoryQueryHandler : IRequestHandler<GetProductsByCategoryQuery, Result<PagedResultWithMore<CategoryProductDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetProductsByCategoryQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<PagedResultWithMore<CategoryProductDto>>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
    {
        var categoryExists = await _context.Categories
            .AnyAsync(
                x => x.Id == request.CategoryId,
                cancellationToken);

        if (!categoryExists)
        {
            return Result<PagedResultWithMore<CategoryProductDto>>.Failure(
                Error.NotFound(
                    "Category.NotFound",
                    "Category was not found."));
        }

        var categoryIds = new HashSet<Guid>
        {
            request.CategoryId
        };

        if (request.IncludeSubcategories)
        {
            var allCategories = await _context.Categories
                .AsNoTracking()
                .Select(x => new
                {
                    x.Id,
                    x.ParentCategoryId
                })
                .ToListAsync(cancellationToken);

            var childrenLookup = allCategories
                .Where(x => x.ParentCategoryId.HasValue)
                .GroupBy(x => x.ParentCategoryId!.Value)
                .ToDictionary(
                    x => x.Key,
                    x => x.Select(c => c.Id).ToList());

            var queue = new Queue<Guid>();
            queue.Enqueue(request.CategoryId);

            while (queue.Count > 0)
            {
                var parentId = queue.Dequeue();

                if (!childrenLookup.TryGetValue(parentId, out var children))
                {
                    continue;
                }

                foreach (var childId in children)
                {
                    if (categoryIds.Add(childId))
                    {
                        queue.Enqueue(childId);
                    }
                }
            }
        }

        var query = _context.Products
            .AsNoTracking()
            .Where(x => categoryIds.Contains(x.CategoryId));

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new CategoryProductDto
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug,
                ShortDescription = x.ShortDescription,
                IsActive = x.IsActive,
                IsFeatured = x.IsFeatured,
                CreatedAt = x.CreatedAt,
                PrimaryImageUrl =
    x.Images
        .Where(i =>
            i.ProductVariantId == null &&
            i.IsPrimary)
        .Select(i => i.ImageUrl)
        .FirstOrDefault()

    ?? x.Variants
        .Where(v => v.IsDefault)
        .SelectMany(v => v.Images)
        .Where(i => i.IsPrimary)
        .Select(i => i.ImageUrl)
        .FirstOrDefault()

    ?? x.Variants
        .Where(v => v.IsDefault)
        .SelectMany(v => v.Images)
        .Select(i => i.ImageUrl)
        .FirstOrDefault()

    ?? x.Variants
        .OrderByDescending(v => v.IsDefault)
        .SelectMany(v => v.Images)
        .Where(i => i.IsPrimary)
        .Select(i => i.ImageUrl)
        .FirstOrDefault()

    ?? x.Variants
        .OrderByDescending(v => v.IsDefault)
        .SelectMany(v => v.Images)
        .Select(i => i.ImageUrl)
        .FirstOrDefault(),

                Variants = x.Variants
                    .Where(v => v.IsActive)
                    .OrderByDescending(v => v.IsDefault)
                    .Select(v => new ProductVarDto
                    {
                        Id = v.Id,
                        SKU = v.SKU,
                        Name = v.Name,
                        Price = v.Price,
                        DiscountPrice = v.DiscountPrice,
                        StockQuantity = v.StockQuantity,
                        IsDefault = v.IsDefault
                    })
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        var result = new PagedResultWithMore<CategoryProductDto>
        {
            Items = items,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };

        return Result<PagedResultWithMore<CategoryProductDto>>.Success(result);
    }
}