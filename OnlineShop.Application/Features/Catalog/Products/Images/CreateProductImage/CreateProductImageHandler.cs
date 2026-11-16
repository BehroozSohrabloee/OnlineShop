using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.Catalog.Products.Images.CreateProductImage;

public sealed class CreateProductImageHandler : IRequestHandler<CreateProductImageCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateProductImageHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateProductImageCommand request, CancellationToken cancellationToken)
    {
        var productExists = await _context.Products
            .AnyAsync(
                x => x.Id == request.ProductId,
                cancellationToken);

        if (!productExists)
        {
            return Result<Guid>.Failure(new Error("Product.NotFound", "Product was not found."));
        }

        if (request.ProductVariantId.HasValue)
        {
            var variantExists = await _context.ProductVariants
                .AnyAsync(
                    x => x.Id == request.ProductVariantId.Value &&
                         x.ProductId == request.ProductId,
                    cancellationToken);

            if (!variantExists)
            {
                return Result<Guid>.Failure(new Error("ProductVariant.NotFound", "Product variant was not found."));
            }
        }

        if (request.IsPrimary)
        {
            var existingPrimaryImages = await _context.ProductImages
                .Where(x =>
                    x.ProductId == request.ProductId &&
                    x.ProductVariantId == request.ProductVariantId &&
                    x.IsPrimary)
                .ToListAsync(cancellationToken);

            foreach (var image in existingPrimaryImages)
            {
                image.IsPrimary = false;
            }
        }

        var productImage = new ProductImage
        {
            Id = Guid.NewGuid(),
            ProductId = request.ProductId,
            ProductVariantId = request.ProductVariantId,
            ImageUrl = request.ImageUrl.Trim(),
            AltText = request.AltText?.Trim(),
            IsPrimary = request.IsPrimary,
            DisplayOrder = request.DisplayOrder,
            CreatedAt = DateTime.UtcNow
        };

        _context.ProductImages.Add(productImage);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(productImage.Id);
    }
}