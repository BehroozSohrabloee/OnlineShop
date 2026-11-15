using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.DeleteProduct;

public sealed class DeleteProductHandler : IRequestHandler<DeleteProductCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public DeleteProductHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
        {
            return Result<Guid>.Failure(
                new Error(
                    "Product.InvalidId",
                    "Product ID is invalid."));
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(
                x => x.Id == request.Id,
                cancellationToken);

        if (product is null)
        {
            return Result<Guid>.Failure(
                new Error(
                    "Product.NotFound",
                    "Product was not found."));
        }

        // 1. Find all product images
        var images = await _context.ProductImages
            .Where(x => x.ProductId == request.Id)
            .ToListAsync(cancellationToken);

        // 2. Remove images first
        _context.ProductImages.RemoveRange(images);

        // 3. Remove product
        // Related variants and attribute values are handled
        // according to their configured cascade relationships.
        _context.Products.Remove(product);

        // 4. Save changes
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(product.Id);
    }
}