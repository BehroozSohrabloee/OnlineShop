namespace OnlineShop.Infrastructure.Payments.Configuration;

public class PaymentGatewayOptions
{
    public const string SectionName = "PaymentGateway";

    public string Provider { get; set; } = "Mock";
}