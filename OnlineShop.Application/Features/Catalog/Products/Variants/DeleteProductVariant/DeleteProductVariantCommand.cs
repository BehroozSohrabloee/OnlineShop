using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Products.Variants.DeleteProductVariant;

public sealed record DeleteProductVariantCommand(
    Guid ProductId,
    Guid VariantId
) : IRequest<Result<Guid>>;