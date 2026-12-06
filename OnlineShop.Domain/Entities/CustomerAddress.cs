namespace OnlineShop.Domain.Entities;

public class CustomerAddress
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    // Address Information
    public string Title { get; set; } = null!;

    public string RecipientName { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    public string Province { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public bool IsDefault { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}