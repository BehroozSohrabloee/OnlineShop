namespace OnlineShop.Application.Common.Models.Payments;

public class PaymentVerificationRequest
{
    public Guid PaymentId { get; set; }

    public string Authority { get; set; } = null!;

    public string? TransactionId { get; set; }

    public decimal ExpectedAmount { get; set; }
}