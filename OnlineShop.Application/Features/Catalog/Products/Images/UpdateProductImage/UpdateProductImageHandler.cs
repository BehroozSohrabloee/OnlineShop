using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Images.UpdateProductImage;

public sealed class UpdateProductImageHandler : IRequestHandler<UpdateProductImageCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductImageHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(UpdateProductImageCommand request, CancellationToken cancellationToken)
    {
        var image = await _context.ProductImages
            .FirstOrDefaultAsync(
                x => x.Id == request.ImageId &&
                     x.ProductId == request.ProductId,
                cancellationToken);

        if (image is null)
        {
            return Result<Guid>.Failure(new Error("ProductImage.NotFound", "Product image was not found."));
        }

        if (request.IsPrimary)
        {
            var existingPrimaryImages = await _context.ProductImages
                .Where(x =>
                    x.ProductId == image.ProductId &&
                    x.ProductVariantId == image.ProductVariantId &&
                    x.IsPrimary &&
                    x.Id != image.Id)
                .ToListAsync(cancellationToken);

            foreach (var existingImage in existingPrimaryImages)
            {
                existingImage.IsPrimary = false;
            }
        }

        image.ImageUrl = request.ImageUrl.Trim();
        image.AltText = request.AltText?.Trim();
        image.IsPrimary = request.IsPrimary;
        image.DisplayOrder = request.DisplayOrder;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(image.Id);
    }
}