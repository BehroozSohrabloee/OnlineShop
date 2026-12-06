using OnlineShop.Domain.Enums;

namespace OnlineShop.Domain.Entities;

public class Payment
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    // Payment Information
    public decimal Amount { get; set; }

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    // Gateway Information
    public string? GatewayName { get; set; }

    public string? Authority { get; set; }

    public string? TransactionId { get; set; }

    public string? GatewayReferenceId { get; set; }

    public string? FailureReason { get; set; }

    // Dates
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? PaidAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    // Navigation Property
    public Order Order { get; set; } = null!;

    public byte[] RowVersion { get; set; } = null!;
}