namespace OnlineShop.Application.Common.Models.Payments;

public class PaymentRequestResult
{
    public bool IsSuccess { get; set; }

    public string? Authority { get; set; }

    public string? PaymentUrl { get; set; }

    public string? ErrorCode { get; set; }

    public string? ErrorMessage { get; set; }
}