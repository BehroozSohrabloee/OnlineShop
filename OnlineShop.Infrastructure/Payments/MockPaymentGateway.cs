using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models.Payments;

namespace OnlineShop.Infrastructure.Payments;

public class MockPaymentGateway : IPaymentGateway
{
    public Task<PaymentRequestResult> RequestPaymentAsync(PaymentRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (request.Amount <= 0)
        {
            return Task.FromResult(new PaymentRequestResult
            {
                IsSuccess = false,
                ErrorCode = "INVALID_AMOUNT",
                ErrorMessage = "Payment amount must be greater than zero."
            });
        }

        var authority = $"MOCK-{request.PaymentId:N}";

        var result = new PaymentRequestResult
        {
            IsSuccess = true,
            Authority = authority,
            PaymentUrl = $"mock://payment/{authority}"
        };

        return Task.FromResult(result);
    }

    public Task<PaymentVerificationResult> VerifyPaymentAsync(PaymentVerificationRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var expectedAuthority = $"MOCK-{request.PaymentId:N}";

        if (request.Authority != expectedAuthority)
        {
            return Task.FromResult(new PaymentVerificationResult
            {
                IsSuccess = false,
                ErrorCode = "INVALID_AUTHORITY",
                ErrorMessage = "Payment authority is invalid."
            });
        }

        var result = new PaymentVerificationResult
        {
            IsSuccess = true,
            TransactionId = $"MOCK-TRX-{request.PaymentId:N}",
            ReferenceId = $"MOCK-REF-{request.PaymentId:N}"
        };

        return Task.FromResult(result);
    }
}