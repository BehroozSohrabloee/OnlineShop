using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Results;
using OnlineShop.Application.Features.Catalog.Categories.Common;

namespace OnlineShop.Application.Features.Catalog.Categories.GetCategoryById;

public sealed class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuery, Result<CategoryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetCategoryByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<CategoryDto>> Handle(GetCategoryByIdQuery query, CancellationToken cancellationToken = default)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .Where(x => x.Id == query.Id)
            .Select(x => new CategoryDto(
                x.Id,
                x.Name,
                x.Slug,
                x.Description,
                x.ParentCategoryId,
                x.IsActive))
            .FirstOrDefaultAsync(cancellationToken);

        if (category is null)
        {
            return Result<CategoryDto>.Failure(new Error("Category.NotFound", "Category was not found."));
        }

        return Result<CategoryDto>.Success(category);
    }
}