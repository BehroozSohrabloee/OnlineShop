using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.ProductAttributes.Options.GetProductAttributeOptions;

public sealed record GetProductAttributeOptionsQuery(
    Guid ProductAttributeId
) : IRequest<Result<List<ProductAttributeOptionDto>>>;