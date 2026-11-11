using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Categories.UpdateCategory;

public sealed class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, Result>
{
    private readonly IApplicationDbContext _context;
   // private readonly IValidator<UpdateCategoryCommand> _validator;

    public UpdateCategoryHandler(IApplicationDbContext context, IValidator<UpdateCategoryCommand> validator)
    {
        _context = context;
       // _validator = validator;
    }

    public async Task<Result> Handle(UpdateCategoryCommand command, CancellationToken cancellationToken = default)
    {
        //var validation = await _validator.ValidateAsync(command, cancellationToken);

        //if (!validation.IsValid)
        //{
        //    var message = string.Join("; ", validation.Errors.Select(x => x.ErrorMessage));

        //    return Result.Failure(new Error("Category.Validation", message));
        //}

        var category = await _context.Categories
            .FirstOrDefaultAsync(x => x.Id == command.Id, cancellationToken);

        if (category is null)
        {
            return Result.Failure(new Error("Category.NotFound", "Category was not found."));
        }

        var slug = command.Slug.Trim().ToLowerInvariant();

        var slugExists = await _context.Categories.AnyAsync(
            x => x.Slug == slug && x.Id != command.Id,
            cancellationToken);

        if (slugExists)
        {
            return Result.Failure(new Error("Category.DuplicateSlug", "A category with this slug already exists."));
        }

        if (command.ParentCategoryId.HasValue)
        {
            if (command.ParentCategoryId == command.Id)
            {
                return Result.Failure(new Error("Category.InvalidParent", "A category cannot be its own parent."));
            }

            var parentExists = await _context.Categories.AnyAsync(
                x => x.Id == command.ParentCategoryId.Value,
                cancellationToken);

            if (!parentExists)
            {
                return Result.Failure(new Error("Category.ParentNotFound", "Parent category was not found."));
            }

            // Prevent creating a circular hierarchy.
            var hierarchy = await _context.Categories
                .AsNoTracking()
                .Select(x => new
                {
                    x.Id,
                    x.ParentCategoryId
                })
                .ToListAsync(cancellationToken);

            var parents = hierarchy.ToDictionary(
                x => x.Id,
                x => x.ParentCategoryId);

            var currentParentId = command.ParentCategoryId;

            while (currentParentId.HasValue)
            {
                if (currentParentId.Value == command.Id)
                {
                    return Result.Failure(new Error("Category.CircularHierarchy", "This parent would create a circular category hierarchy."));
                }

                if (!parents.TryGetValue(
                    currentParentId.Value,
                    out currentParentId))
                {
                    break;
                }
            }
        }

        category.Name = command.Name.Trim();
        category.Slug = slug;
        category.Description = command.Description?.Trim();
        category.ParentCategoryId = command.ParentCategoryId;
        category.IsActive = command.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}