using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Categories.MoveCategory;

public sealed class MoveCategoryCommandHandler
    : IRequestHandler<MoveCategoryCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public MoveCategoryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(
        MoveCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(
                x => x.Id == request.CategoryId,
                cancellationToken);

        if (category is null)
        {
            return Result.Failure(
                Error.NotFound(
                    "Category.NotFound",
                    "Category was not found."));
        }

        if (request.NewParentCategoryId == category.Id)
        {
            return Result.Failure(
                Error.Conflict(
                    "Category.InvalidParent",
                    "A category cannot be its own parent."));
        }

        if (request.NewParentCategoryId.HasValue)
        {
            var newParent = await _context.Categories
                .FirstOrDefaultAsync(
                    x => x.Id == request.NewParentCategoryId.Value,
                    cancellationToken);

            if (newParent is null)
            {
                return Result.Failure(
                    Error.NotFound(
                        "ParentCategory.NotFound",
                        "New parent category was not found."));
            }

            var descendants = await _context.Categories
                .AsNoTracking()
                .Select(x => new
                {
                    x.Id,
                    x.ParentCategoryId
                })
                .ToListAsync(cancellationToken);

            var childrenLookup = descendants
                .Where(x => x.ParentCategoryId.HasValue)
                .GroupBy(x => x.ParentCategoryId!.Value)
                .ToDictionary(
                    x => x.Key,
                    x => x.Select(c => c.Id).ToList());

            var queue = new Queue<Guid>();
            queue.Enqueue(category.Id);

            while (queue.Count > 0)
            {
                var currentId = queue.Dequeue();

                if (!childrenLookup.TryGetValue(currentId, out var children))
                {
                    continue;
                }

                foreach (var childId in children)
                {
                    if (childId == request.NewParentCategoryId.Value)
                    {
                        return Result.Failure(
                            Error.Conflict(
                                "Category.CircularReference",
                                "A category cannot be moved under one of its descendants."));
                    }

                    queue.Enqueue(childId);
                }
            }
        }

        category.ParentCategoryId = request.NewParentCategoryId;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}