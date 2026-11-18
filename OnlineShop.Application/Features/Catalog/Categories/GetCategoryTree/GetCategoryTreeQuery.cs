using MediatR;
using OnlineShop.Application.Common.Results;

namespace OnlineShop.Application.Features.Catalog.Categories.GetCategoryTree;

public sealed record GetCategoryTreeQuery(
    bool? IsActive = null
) : IRequest<Result<List<CategoryTreeDto>>>;