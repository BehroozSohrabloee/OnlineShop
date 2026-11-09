using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Results;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.Catalog.Categories.CreateCategory;

public sealed class CreateCategoryHandler
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<CreateCategoryCommand> _validator;

    public CreateCategoryHandler(IApplicationDbContext context, IValidator<CreateCategoryCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<Result<Guid>> Handle(
        CreateCategoryCommand command,
        CancellationToken cancellationToken = default)
    {
        // 1. Validate request
        var validationResult = await _validator.ValidateAsync(
            command,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            var message = string.Join(
                "; ",
                validationResult.Errors.Select(x => x.ErrorMessage));

            return Result<Guid>.Failure(
                new Error("Category.Validation", message));
        }

        // 2. Check duplicate slug
        var slugExists = await _context.Categories.AnyAsync(
            x => x.Slug == command.Slug,
            cancellationToken);

        if (slugExists)
        {
            return Result<Guid>.Failure(
                new Error(
                    "Category.DuplicateSlug",
                    "A category with this slug already exists."));
        }

        // 3. Check parent category
        if (command.ParentCategoryId.HasValue)
        {
            var parentExists = await _context.Categories.AnyAsync(
                x => x.Id == command.ParentCategoryId.Value,
                cancellationToken);

            if (!parentExists)
            {
                return Result<Guid>.Failure(
                    new Error(
                        "Category.ParentNotFound",
                        "Parent category was not found."));
            }
        }

        // 4. Create category
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = command.Name.Trim(),
            Slug = command.Slug.Trim().ToLowerInvariant(),
            Description = command.Description?.Trim(),
            ParentCategoryId = command.ParentCategoryId,
            IsActive = true
        };

        // 5. Save
        await _context.Categories.AddAsync(
            category,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(category.Id);
    }
}