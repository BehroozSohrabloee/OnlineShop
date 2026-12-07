using OnlineShop.Application.Common.Models.Payments;

namespace OnlineShop.Application.Common.Interfaces;

public interface IPaymentGateway
{
    Task<PaymentRequestResult> RequestPaymentAsync(PaymentRequest request, CancellationToken cancellationToken = default);

    Task<PaymentVerificationResult> GetPaymentStatusAsync(PaymentStatusRequest request, CancellationToken cancellationToken = default);

    Task<PaymentVerificationResult> VerifyPaymentAsync(PaymentVerificationRequest request, CancellationToken cancellationToken = default);

    string GetPaymentUrl(string authority);
}