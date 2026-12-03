using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Images.DeleteProductImage;

public sealed class DeleteProductImageHandler : IRequestHandler<DeleteProductImageCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly IImageStorageService _imageStorageService;

    public DeleteProductImageHandler(IApplicationDbContext context, IImageStorageService imageStorageService)
    {
        _context = context;
        _imageStorageService = imageStorageService;
    }

    public async Task<Result<Guid>> Handle(DeleteProductImageCommand request, CancellationToken cancellationToken)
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

        var imageId = image.Id;
        var imageUrl = image.ImageUrl;

        _context.ProductImages.Remove(image);

        await _context.SaveChangesAsync(cancellationToken);

        await _imageStorageService.DeleteAsync(
            imageUrl,
            cancellationToken);

        return Result<Guid>.Success(imageId);
    }
}