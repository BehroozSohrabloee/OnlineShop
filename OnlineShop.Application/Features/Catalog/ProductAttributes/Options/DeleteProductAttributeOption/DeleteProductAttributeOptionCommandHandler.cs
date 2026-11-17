using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.Options.DeleteProductAttributeOption;

public sealed class DeleteProductAttributeOptionCommandHandler    : IRequestHandler<DeleteProductAttributeOptionCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteProductAttributeOptionCommandHandler(        IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(        DeleteProductAttributeOptionCommand request,        CancellationToken cancellationToken)
    {
        var option = await _context.ProductAttributeOptions
            .FirstOrDefaultAsync(
                x => x.Id == request.Id,
                cancellationToken);

        if (option is null)
        {
            return Result.Failure(
                Error.NotFound(
                    "ProductAttributeOption.NotFound",
                    "Product attribute option was not found."));
        }

        var hasProductValues = await _context.ProductAttributeValues
            .AnyAsync(
                x => x.ProductAttributeOptionId == request.Id,
                cancellationToken);

        var hasVariantValues = await _context.ProductVariantAttributeValues
            .AnyAsync(
                x => x.ProductAttributeOptionId == request.Id,
                cancellationToken);

        if (hasProductValues || hasVariantValues)
        {
            return Result.Failure(
                Error.Conflict(
                    "ProductAttributeOption.InUse",
                    "This option cannot be deleted because it is used by products or product variants."));
        }

        _context.ProductAttributeOptions.Remove(option);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}