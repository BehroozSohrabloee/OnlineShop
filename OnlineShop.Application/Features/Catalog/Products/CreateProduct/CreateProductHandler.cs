
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.Catalog.Products.CreateProduct;

public sealed class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateProductHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // 1. Check whether the category exists.
        var categoryExists = await _context.Categories
            .AnyAsync(
                x => x.Id == request.CategoryId,
                cancellationToken);

        if (!categoryExists)
        {
            return Result<Guid>.Failure(new Error("Product.CategoryNotFound", "The selected category does not exist."));
        }

        // 2. Check whether the product slug already exists.
        var slug = request.Slug.Trim();

        var slugExists = await _context.Products
            .AnyAsync(
                x => x.Slug == slug,
                cancellationToken);

        if (slugExists)
        {
            return Result<Guid>.Failure(new Error("Product.DuplicateSlug", "A product with this slug already exists."));
        }

        // 3. Normalize SKU values.
        var variants = request.Variants
            .Select(x => new
            {
                Request = x,
                SKU = x.SKU.Trim()
            })
            .ToList();

        // 4. Check SKU uniqueness in the database.
        foreach (var variant in variants)
        {
            var skuExists = await _context.ProductVariants
                .AnyAsync(
                    x => x.SKU == variant.SKU,
                    cancellationToken);

            if (skuExists)
            {
                return Result<Guid>.Failure(
                    new Error("Product.DuplicateSKU", $"The SKU '{variant.SKU}' already exists."));
            }
        }

        // 5. Create the product.
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Slug = slug,
            Description = request.Description,
            ShortDescription = request.ShortDescription,
            CategoryId = request.CategoryId,
            IsActive = request.IsActive,
            IsFeatured = request.IsFeatured,
            CreatedAt = DateTime.UtcNow
        };

        // 6. Create product variants.
        foreach (var item in variants)
        {
            var variant = item.Request;

            product.Variants.Add(new ProductVariant
            {
                Id = Guid.NewGuid(),
                ProductId = product.Id,
                SKU = item.SKU,
                Name = variant.Name,
                Price = variant.Price,
                DiscountPrice = variant.DiscountPrice,
                StockQuantity = variant.StockQuantity,
                IsDefault = variant.IsDefault,
                IsActive = variant.IsActive,
                CreatedAt = DateTime.UtcNow
            });
        }

        // 7. Save product and all variants together.
        _context.Products.Add(product);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(product.Id);
    }
}
