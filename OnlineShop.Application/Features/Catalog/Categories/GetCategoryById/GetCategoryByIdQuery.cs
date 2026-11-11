using MediatR;
using OnlineShop.Application.Common.Results;
using OnlineShop.Application.Features.Catalog.Categories.Common;

namespace OnlineShop.Application.Features.Catalog.Categories.GetCategoryById;

public sealed record GetCategoryByIdQuery(Guid Id)
    : IRequest<Result<CategoryDto>>;