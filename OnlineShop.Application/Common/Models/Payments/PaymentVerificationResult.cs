namespace OnlineShop.Application.Common.Models.Payments;

public class PaymentVerificationResult
{
    public PaymentVerificationStatus Status { get; set; }        = PaymentVerificationStatus.Unknown;

    public bool IsSuccess => Status == PaymentVerificationStatus.Successful;

    public string? TransactionId { get; set; }

    public string? ReferenceId { get; set; }

    public string? ErrorCode { get; set; }

    public string? ErrorMessage { get; set; }

    public decimal? VerifiedAmount { get; set; }
}