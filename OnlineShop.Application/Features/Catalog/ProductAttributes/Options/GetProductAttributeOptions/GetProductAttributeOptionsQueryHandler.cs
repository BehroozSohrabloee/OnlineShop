using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Errors;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.Options.GetProductAttributeOptions;

public sealed class GetProductAttributeOptionsQueryHandler : IRequestHandler<GetProductAttributeOptionsQuery, Result<List<ProductAttributeOptionDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetProductAttributeOptionsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<ProductAttributeOptionDto>>> Handle(GetProductAttributeOptionsQuery request, CancellationToken cancellationToken)
    {
        var attributeExists = await _context.ProductAttributes
            .AnyAsync(
                x => x.Id == request.ProductAttributeId,
                cancellationToken);

        if (!attributeExists)
        {
            return Result<List<ProductAttributeOptionDto>>.Failure(
                Error.NotFound(
                    "ProductAttribute.NotFound",
                    "Product attribute was not found."));
        }

        var options = await _context.ProductAttributeOptions
            .AsNoTracking()
            .Where(x => x.ProductAttributeId == request.ProductAttributeId)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Value)
            .Select(x => new ProductAttributeOptionDto(
                x.Id,
                x.ProductAttributeId,
                x.Value,
                x.DisplayName,
                x.DisplayOrder,
                x.IsActive
            ))
            .ToListAsync(cancellationToken);

        return Result<List<ProductAttributeOptionDto>>.Success(options);
    }
}