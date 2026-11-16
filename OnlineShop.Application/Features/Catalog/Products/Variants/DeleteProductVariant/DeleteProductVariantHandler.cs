using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.DeleteProductVariant;

public sealed class DeleteProductVariantHandler : IRequestHandler<DeleteProductVariantCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public DeleteProductVariantHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(DeleteProductVariantCommand request, CancellationToken cancellationToken)
    {
        var productExists = await _context.Products
            .AnyAsync(
                x => x.Id == request.ProductId,
                cancellationToken);

        if (!productExists)
        {
            return Result<Guid>.Failure(new Error("Product.NotFound", "Product was not found."));
        }

        var variant = await _context.ProductVariants
            .FirstOrDefaultAsync(
                x => x.Id == request.VariantId &&
                     x.ProductId == request.ProductId,
                cancellationToken);

        if (variant is null)
        {
            return Result<Guid>.Failure(new Error("ProductVariant.NotFound", "Product variant was not found."));
        }

        var variants = await _context.ProductVariants
            .Where(x => x.ProductId == request.ProductId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        if (variants.Count <= 1)
        {
            return Result<Guid>.Failure(new Error("ProductVariant.CannotDeleteLastVariant", "A product must have at least one variant."));
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            if (variant.IsDefault)
            {
                var replacement = variants
                    .Where(x => x.Id != variant.Id)
                    .OrderByDescending(x => x.IsActive)
                    .ThenBy(x => x.CreatedAt)
                    .First();

                variant.IsDefault = false;

                await _context.SaveChangesAsync(cancellationToken);

                replacement.IsDefault = true;
            }

            var images = await _context.ProductImages
                .Where(x => x.ProductVariantId == variant.Id)
                .ToListAsync(cancellationToken);

            _context.ProductImages.RemoveRange(images);

            _context.ProductVariants.Remove(variant);

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return Result<Guid>.Success(variant.Id);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}