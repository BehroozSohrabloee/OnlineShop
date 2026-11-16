using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.UpdateProductAttribute;

public sealed record UpdateProductAttributeCommand(
    Guid Id,
    string Name,
    string Code,
    bool IsVariantAttribute
) : IRequest<Result>;