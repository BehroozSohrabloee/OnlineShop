using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Attributes.DeleteProductAttributeValue;

public sealed class DeleteProductAttributeValueCommandHandler    : IRequestHandler<DeleteProductAttributeValueCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteProductAttributeValueCommandHandler(        IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(        DeleteProductAttributeValueCommand request,        CancellationToken cancellationToken)
    {
        var attributeValue = await _context.ProductAttributeValues
            .FirstOrDefaultAsync(
                x => x.Id == request.ProductAttributeValueId
                  && x.ProductId == request.ProductId,
                cancellationToken);

        if (attributeValue is null)
        {
            return Result.Failure(
                Error.NotFound(
                    "ProductAttributeValue.NotFound",
                    "Product attribute value was not found."));
        }

        _context.ProductAttributeValues.Remove(attributeValue);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}