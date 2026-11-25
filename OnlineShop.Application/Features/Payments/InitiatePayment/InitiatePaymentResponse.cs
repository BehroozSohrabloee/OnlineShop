using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Payments.InitiatePayment;

public class InitiatePaymentResponse
{
    public Guid PaymentId { get; set; }

    public Guid OrderId { get; set; }

    public string OrderNumber { get; set; } = null!;

    public decimal Amount { get; set; }

    public PaymentStatus Status { get; set; }

    public bool IsSuccess { get; set; }

    public string? PaymentUrl { get; set; }

    public string? ErrorMessage { get; set; }
}