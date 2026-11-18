namespace OnlineShop.Application.Features.Catalog.Categories.GetCategoryTree;

public sealed class CategoryTreeDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public List<CategoryTreeDto> Children { get; set; } = [];
}