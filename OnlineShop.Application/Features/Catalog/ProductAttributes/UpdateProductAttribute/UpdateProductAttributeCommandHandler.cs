using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.UpdateProductAttribute;

public sealed class UpdateProductAttributeCommandHandler : IRequestHandler<UpdateProductAttributeCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductAttributeCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateProductAttributeCommand request, CancellationToken cancellationToken)
    {
        var attribute = await _context.ProductAttributes
            .FirstOrDefaultAsync(
                x => x.Id == request.Id,
                cancellationToken);

        if (attribute is null)
        {
            return Result.Failure(Error.NotFound("ProductAttribute.NotFound", "Product attribute was not found."));
        }

        var name = request.Name.Trim();
        var code = request.Code.Trim().ToUpperInvariant();

        var duplicateExists = await _context.ProductAttributes
            .AnyAsync(
                x => x.Id != request.Id &&
                     (x.Name.ToLower() == name.ToLower() ||
                      x.Code == code),
                cancellationToken);

        if (duplicateExists)
        {
            return Result.Failure(Error.Conflict("ProductAttribute.Duplicate", "Another product attribute with this name or code already exists."));
        }

        attribute.Name = name;
        attribute.Code = code;
        attribute.IsVariantAttribute = request.IsVariantAttribute;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}