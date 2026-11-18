using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Categories.GetCategoryTree;

public sealed class GetCategoryTreeQueryHandler    : IRequestHandler<GetCategoryTreeQuery, Result<List<CategoryTreeDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetCategoryTreeQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<CategoryTreeDto>>> Handle(        GetCategoryTreeQuery request,        CancellationToken cancellationToken)
    {
        var query = _context.Categories
            .AsNoTracking()
            .AsQueryable();

        if (request.IsActive.HasValue)
        {
            query = query.Where(x =>
                x.IsActive == request.IsActive.Value);
        }

        var categories = await query
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Name)
            .Select(x => new CategoryTreeDto
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug,
                Description = x.Description,
                ImageUrl = x.ImageUrl,
                DisplayOrder = x.DisplayOrder,
                IsActive = x.IsActive
            })
            .ToListAsync(cancellationToken);

        var categoryLookup = categories.ToDictionary(x => x.Id);

        var rootCategories = new List<CategoryTreeDto>();

        var parentRelations = await _context.Categories
            .AsNoTracking()
            .Select(x => new
            {
                x.Id,
                x.ParentCategoryId
            })
            .ToListAsync(cancellationToken);

        var parentLookup = parentRelations.ToDictionary(
            x => x.Id,
            x => x.ParentCategoryId);

        foreach (var category in categories)
        {
            var parentId = parentLookup[category.Id];

            if (parentId.HasValue &&
                categoryLookup.TryGetValue(parentId.Value, out var parent))
            {
                parent.Children.Add(category);
            }
            else
            {
                rootCategories.Add(category);
            }
        }

        return Result<List<CategoryTreeDto>>.Success(rootCategories);
    }
}