namespace OnlineShop.Domain.Entities;

public class Category
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public Guid? ParentCategoryId { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    // Navigation Properties

    public Category? ParentCategory { get; set; }

    public ICollection<Category> Children { get; set; }
        = new List<Category>();

    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}