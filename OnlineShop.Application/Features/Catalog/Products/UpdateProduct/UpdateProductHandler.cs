using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.UpdateProduct;

public sealed class UpdateProductHandler : IRequestHandler<UpdateProductCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        // 1. Find product
        var product = await _context.Products
            .FirstOrDefaultAsync(
                x => x.Id == request.Id,
                cancellationToken);

        if (product is null)
        {
            return Result<Guid>.Failure(new Error("Product.NotFound", "Product was not found."));
        }

        // 2. Check category
        var categoryExists = await _context.Categories
            .AnyAsync(
                x => x.Id == request.CategoryId,
                cancellationToken);

        if (!categoryExists)
        {
            return Result<Guid>.Failure(new Error("Product.CategoryNotFound", "The selected category does not exist."));
        }

        // 3. Check duplicate slug
        var slug = request.Slug.Trim();

        var slugExists = await _context.Products
            .AnyAsync(
                x => x.Id != request.Id && x.Slug == slug,
                cancellationToken);

        if (slugExists)
        {
            return Result<Guid>.Failure(new Error("Product.DuplicateSlug", "A product with this slug already exists."));
        }

        // 4. Update product
        product.Name = request.Name.Trim();
        product.Slug = slug;
        product.Description = request.Description?.Trim();
        product.ShortDescription = request.ShortDescription?.Trim();
        product.CategoryId = request.CategoryId;
        product.IsActive = request.IsActive;
        product.IsFeatured = request.IsFeatured;
        product.UpdatedAt = DateTime.UtcNow;

        // 5. Save changes
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(product.Id);
    }
}