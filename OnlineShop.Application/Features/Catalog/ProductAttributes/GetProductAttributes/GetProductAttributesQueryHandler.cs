using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.GetProductAttributes;

public sealed class GetProductAttributesQueryHandler : IRequestHandler<GetProductAttributesQuery, Result<List<ProductAttributeDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetProductAttributesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<ProductAttributeDto>>> Handle(GetProductAttributesQuery request, CancellationToken cancellationToken)
    {
        var attributes = await _context.ProductAttributes
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new ProductAttributeDto(
                x.Id,
                x.Name,
                x.Code,
                x.IsVariantAttribute
            ))
            .ToListAsync(cancellationToken);

        return Result<List<ProductAttributeDto>>.Success(attributes);
    }
}