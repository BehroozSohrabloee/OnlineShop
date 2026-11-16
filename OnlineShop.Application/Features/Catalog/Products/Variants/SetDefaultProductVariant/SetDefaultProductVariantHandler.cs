using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Results;
using MediatR;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.SetDefaultProductVariant;

public sealed class SetDefaultProductVariantHandler : IRequestHandler<SetDefaultProductVariantCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public SetDefaultProductVariantHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(SetDefaultProductVariantCommand request, CancellationToken cancellationToken)
    {
        var productExists = await _context.Products
            .AnyAsync(
                x => x.Id == request.ProductId,
                cancellationToken);

        if (!productExists)
        {
            return Result<Guid>.Failure(new Error("Product.NotFound", "Product was not found."));
        }

        var selectedVariant = await _context.ProductVariants
            .FirstOrDefaultAsync(
                x => x.Id == request.VariantId &&
                     x.ProductId == request.ProductId,
                cancellationToken);

        if (selectedVariant is null)
        {
            return Result<Guid>.Failure(new Error("ProductVariant.NotFound", "Product variant was not found."));
        }

        if (selectedVariant.IsDefault)
            return Result<Guid>.Success(selectedVariant.Id);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var currentDefault = await _context.ProductVariants
                .FirstOrDefaultAsync(
                    x => x.ProductId == request.ProductId &&
                         x.IsDefault,
                    cancellationToken);

            if (currentDefault is not null)
            {
                currentDefault.IsDefault = false;

                await _context.SaveChangesAsync(cancellationToken);
            }

            selectedVariant.IsDefault = true;

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return Result<Guid>.Success(selectedVariant.Id);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}