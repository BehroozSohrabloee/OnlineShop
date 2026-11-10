namespace OnlineShop.Application.Features.Catalog.Categories.Common;

public sealed record CategoryDto(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    Guid? ParentCategoryId,
    bool IsActive);