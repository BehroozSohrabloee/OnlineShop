using MediatR;

namespace OnlineShop.Application.Features.Payments.VerifyPayment;

public class VerifyPaymentCommand : IRequest<VerifyPaymentResponse>
{
    public string Authority { get; set; } = null!;

    public string? TransactionId { get; set; }
}