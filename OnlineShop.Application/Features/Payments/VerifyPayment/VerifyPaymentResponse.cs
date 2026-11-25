using OnlineShop.Domain.Enums;

namespace OnlineShop.Application.Features.Payments.VerifyPayment;

public class VerifyPaymentResponse
{
    public Guid PaymentId { get; set; }

    public Guid OrderId { get; set; }

    public string OrderNumber { get; set; } = null!;

    public decimal Amount { get; set; }

    public PaymentStatus PaymentStatus { get; set; }

    public OrderStatus OrderStatus { get; set; }

    public bool IsSuccess { get; set; }

    public string? TransactionId { get; set; }

    public string? ReferenceId { get; set; }

    public string? ErrorMessage { get; set; }
}