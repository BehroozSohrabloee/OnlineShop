using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.Catalog.Categories.Common;

namespace OnlineShop.Application.Features.Catalog.Categories.GetCategories;

public sealed class GetCategoriesHandler : IRequestHandler<GetCategoriesQuery, IReadOnlyList<CategoryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetCategoriesHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CategoryDto>> Handle(GetCategoriesQuery query, CancellationToken cancellationToken = default)
    {
        var categories = _context.Categories.AsNoTracking().AsQueryable();

        if (query.IsActive.HasValue)
        {
            categories = categories.Where(x => x.IsActive == query.IsActive.Value);
        }

        if (query.IncludeRootCategories)
        {
            categories = categories.Where(x => x.ParentCategoryId == null);
        }
        else if (query.ParentCategoryId.HasValue)
        {
            categories = categories.Where(x => x.ParentCategoryId == query.ParentCategoryId);
        }

        return await categories
            .OrderBy(x => x.Name)
            .Select(x => new CategoryDto(
                x.Id,
                x.Name,
                x.Slug,
                x.Description,
                x.ParentCategoryId,
                x.IsActive))
            .ToListAsync(cancellationToken);
    }
}