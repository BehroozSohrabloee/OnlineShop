namespace OnlineShop.Application.Common.Models.Payments;

public class PaymentRequest
{
    public Guid PaymentId { get; set; }

    public Guid OrderId { get; set; }

    public string OrderNumber { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Description { get; set; } = null!;

    public string CallbackUrl { get; set; } = null!;

    public string? Mobile { get; set; }

    public string? Email { get; set; }
}