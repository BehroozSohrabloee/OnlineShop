namespace OnlineShop.Application.Common.Models.Payments;

public class MockPaymentCompletionRequest
{
    public string Authority { get; set; } = string.Empty;

    public bool IsSuccessful { get; set; }
}