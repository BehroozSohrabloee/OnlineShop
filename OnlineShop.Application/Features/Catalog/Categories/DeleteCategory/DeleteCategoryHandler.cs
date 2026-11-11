using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Categories.DeleteCategory;

public sealed class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteCategoryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(DeleteCategoryCommand command, CancellationToken cancellationToken = default)
    {
        if (command.Id == Guid.Empty)
        {
            return Result.Failure(new Error("Category.InvalidId", "Category ID is invalid."));
        }

        var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == command.Id, cancellationToken);

        if (category is null)
        {
            return Result.Failure(new Error("Category.NotFound", "Category was not found."));
        }

        var hasProducts = await _context.Products.AnyAsync(x => x.CategoryId == command.Id, cancellationToken);

        if (hasProducts)
        {
            return Result.Failure(new Error("Category.HasProducts", "Category cannot be deleted because it contains products."));
        }

        var hasChildren = await _context.Categories.AnyAsync(x => x.ParentCategoryId == command.Id, cancellationToken);

        if (hasChildren)
        {
            return Result.Failure(new Error("Category.HasChildren", "Category cannot be deleted because it contains subcategories."));
        }

        _context.Categories.Remove(category);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}