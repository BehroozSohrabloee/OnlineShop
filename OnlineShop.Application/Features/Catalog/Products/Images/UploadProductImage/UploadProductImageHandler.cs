
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Results;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Features.Catalog.Products.Images.UploadProductImage;

public sealed class UploadProductImageHandler : IRequestHandler<UploadProductImageCommand, Result<UploadProductImageResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IImageStorageService _imageStorageService;

    public UploadProductImageHandler(IApplicationDbContext context, IImageStorageService imageStorageService)
    {
        _context = context;
        _imageStorageService = imageStorageService;
    }

    public async Task<Result<UploadProductImageResponse>> Handle(UploadProductImageCommand request, CancellationToken cancellationToken)
    {
        // 1. Check product
        var product = await _context.Products
            .FirstOrDefaultAsync(
                x => x.Id == request.ProductId,
                cancellationToken);

        if (product is null)
        {
            return Result<UploadProductImageResponse>.Failure(
                new Error(
                    "Product.NotFound",
                    "Product was not found."));
        }

        // 2. Check variant if provided
        if (request.ProductVariantId.HasValue)
        {
            var variantExists = await _context.ProductVariants
                .AnyAsync(
                    x => x.Id == request.ProductVariantId.Value &&
                         x.ProductId == request.ProductId,
                    cancellationToken);

            if (!variantExists)
            {
                return Result<UploadProductImageResponse>.Failure(
                    new Error(
                        "ProductVariant.NotFound",
                        "Product variant was not found."));
            }
        }

        // 3. Prepare image extension
        var extension = Path.GetExtension(request.File.FileName)
            .ToLowerInvariant();

        // 4. Save image file
        string imageUrl;

        await using (var stream = request.File.OpenReadStream())
        {
            imageUrl = await _imageStorageService.SaveAsync(
                stream,
                extension,
                cancellationToken);
        }

        try
        {
            // 5. Remove previous primary image in same scope
            if (request.IsPrimary)
            {
                var previousPrimaryImages = await _context.ProductImages
                    .Where(x =>
                        x.ProductId == request.ProductId &&
                        x.ProductVariantId == request.ProductVariantId &&
                        x.IsPrimary)
                    .ToListAsync(cancellationToken);

                foreach (var image in previousPrimaryImages)
                {
                    image.IsPrimary = false;
                }
            }

            // 6. Create image entity
            var productImage = new ProductImage
            {
                Id = Guid.NewGuid(),
                ProductId = request.ProductId,
                ProductVariantId = request.ProductVariantId,
                ImageUrl = imageUrl,
                AltText = request.AltText?.Trim(),
                IsPrimary = request.IsPrimary,
                DisplayOrder = request.DisplayOrder,
                CreatedAt = DateTime.UtcNow
            };

            _context.ProductImages.Add(productImage);

            await _context.SaveChangesAsync(cancellationToken);

            // 7. Return response
            var response = new UploadProductImageResponse(
                productImage.Id,
                productImage.ProductId,
                productImage.ProductVariantId,
                productImage.ImageUrl,
                productImage.AltText,
                productImage.IsPrimary,
                productImage.DisplayOrder,
                productImage.CreatedAt);

            return Result<UploadProductImageResponse>.Success(response);
        }
        catch
        {
            // Remove uploaded file if database operation fails
            await _imageStorageService.DeleteAsync(
                imageUrl,
                CancellationToken.None);

            throw;
        }
    }
}
