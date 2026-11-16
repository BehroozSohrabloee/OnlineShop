using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.DeleteProductAttribute;

public sealed class DeleteProductAttributeCommandHandler : IRequestHandler<DeleteProductAttributeCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteProductAttributeCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(DeleteProductAttributeCommand request, CancellationToken cancellationToken)
    {
        var attribute = await _context.ProductAttributes
            .FirstOrDefaultAsync(
                x => x.Id == request.Id,
                cancellationToken);

        if (attribute is null)
        {
            return Result.Failure(Error.NotFound("ProductAttribute.NotFound", "Product attribute was not found."));
        }

        var hasProductValues = await _context.ProductAttributeValues
            .AnyAsync(
                x => x.ProductAttributeId == request.Id,
                cancellationToken);

        var hasVariantValues = await _context.ProductVariantAttributeValues
            .AnyAsync(
                x => x.ProductAttributeId == request.Id,
                cancellationToken);

        var hasOptions = await _context.ProductAttributeOptions
            .AnyAsync(
                x => x.ProductAttributeId == request.Id,
                cancellationToken);

        if (hasProductValues || hasVariantValues || hasOptions)
        {
            return Result.Failure(Error.Conflict("ProductAttribute.InUse", "This attribute cannot be deleted because it is used by products, variants, or has options."));
        }

        _context.ProductAttributes.Remove(attribute);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}