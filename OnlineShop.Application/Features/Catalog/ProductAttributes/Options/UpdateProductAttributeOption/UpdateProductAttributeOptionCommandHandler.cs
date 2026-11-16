using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.Options.UpdateProductAttributeOption;

public sealed class UpdateProductAttributeOptionCommandHandler    : IRequestHandler<UpdateProductAttributeOptionCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductAttributeOptionCommandHandler(        IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(        UpdateProductAttributeOptionCommand request,        CancellationToken cancellationToken)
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

        var value = request.Value.Trim();

        var normalizedValue = value.ToUpperInvariant();

        var duplicateExists = await _context.ProductAttributeOptions
            .AnyAsync(
                x => x.ProductAttributeId == option.ProductAttributeId &&
                     x.Id != request.Id &&
                     x.Value.ToUpper() == normalizedValue,
                cancellationToken);

        if (duplicateExists)
        {
            return Result.Failure(
                Error.Conflict(
                    "ProductAttributeOption.Duplicate",
                    "Another option with this value already exists for this attribute."));
        }

        option.Value = value;

        option.DisplayName = string.IsNullOrWhiteSpace(request.DisplayName)
            ? null
            : request.DisplayName.Trim();

        option.DisplayOrder = request.DisplayOrder;
        option.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}