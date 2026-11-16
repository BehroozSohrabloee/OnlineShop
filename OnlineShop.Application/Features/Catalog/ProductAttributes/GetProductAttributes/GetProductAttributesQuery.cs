using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.GetProductAttributes;

public sealed record GetProductAttributesQuery
    : IRequest<Result<List<ProductAttributeDto>>>;