using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.Attributes.DeleteProductVariantAttributeValue;

public sealed class DeleteProductVariantAttributeValueCommandHandler : IRequestHandler<DeleteProductVariantAttributeValueCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteProductVariantAttributeValueCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(DeleteProductVariantAttributeValueCommand request, CancellationToken cancellationToken)
    {
        var attributeValue = await _context.ProductVariantAttributeValues
            .FirstOrDefaultAsync(
                x => x.Id == request.ProductVariantAttributeValueId
                  && x.ProductVariantId == request.ProductVariantId
                  && x.ProductVariant.ProductId == request.ProductId,
                cancellationToken);

        if (attributeValue is null)
        {
            return Result.Failure(
                Error.NotFound(
                    "ProductVariantAttributeValue.NotFound",
                    "Product variant attribute value was not found."));
        }

        _context.ProductVariantAttributeValues.Remove(attributeValue);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}