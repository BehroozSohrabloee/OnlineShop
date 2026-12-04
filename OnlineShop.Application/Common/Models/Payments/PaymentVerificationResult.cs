namespace OnlineShop.Application.Common.Models.Payments;

public class PaymentVerificationResult
{
    public bool IsSuccess { get; set; }

    public string? TransactionId { get; set; }

    public string? ReferenceId { get; set; }

    public string? ErrorCode { get; set; }

    public string? ErrorMessage { get; set; }

    public decimal? VerifiedAmount { get; set; }
}