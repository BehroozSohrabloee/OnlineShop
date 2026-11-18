using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Categories.MoveCategory;

public sealed record MoveCategoryCommand(
    Guid CategoryId,
    Guid? NewParentCategoryId
) : IRequest<Result>;