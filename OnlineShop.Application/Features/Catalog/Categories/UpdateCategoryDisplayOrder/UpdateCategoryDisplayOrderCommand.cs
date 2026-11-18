using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Categories.UpdateCategoryDisplayOrder;

public sealed record UpdateCategoryDisplayOrderCommand(
    Guid CategoryId,
    int DisplayOrder
) : IRequest<Result>;