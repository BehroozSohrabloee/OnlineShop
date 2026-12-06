namespace OnlineShop.Application.Common.Models.Payments;

public class PaymentStatusRequest
{
    public Guid PaymentId { get; set; }

    public string Authority { get; set; } = null!;

    public decimal ExpectedAmount { get; set; }
}