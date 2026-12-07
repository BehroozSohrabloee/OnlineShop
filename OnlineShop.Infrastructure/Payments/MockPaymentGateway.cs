using System.Collections.Concurrent;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models.Payments;

namespace OnlineShop.Infrastructure.Payments;

public class MockPaymentGateway : IPaymentGateway
{
    private sealed record MockPaymentState(
        decimal Amount,
        bool? IsSuccessful = null
    );

    private static readonly ConcurrentDictionary<string, MockPaymentState> PaymentStates = new();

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

        PaymentStates[authority] = new MockPaymentState(
            request.Amount
        );

        return Task.FromResult(new PaymentRequestResult
        {
            IsSuccess = true,
            Authority = authority,
            PaymentUrl = $"mock://payment/{authority}"
        });
    }

    public void SetPaymentOutcome(string authority, bool isSuccessful)
    {
        if (!PaymentStates.TryGetValue(authority, out var state))
        {
            throw new InvalidOperationException(
                "Mock payment authority was not found."
            );
        }

        PaymentStates[authority] = state with
        {
            IsSuccessful = isSuccessful
        };
    }

    public Task<PaymentVerificationResult> VerifyPaymentAsync(PaymentVerificationRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!PaymentStates.TryGetValue(
                request.Authority,
                out var state))
        {
            return Task.FromResult(new PaymentVerificationResult
            {
                Status = PaymentVerificationStatus.Failed,
                ErrorCode = "INVALID_AUTHORITY",
                ErrorMessage = "Payment authority is invalid."
            });
        }

        if (request.Authority != $"MOCK-{request.PaymentId:N}")
        {
            return Task.FromResult(new PaymentVerificationResult
            {
                Status = PaymentVerificationStatus.Failed,
                ErrorCode = "INVALID_AUTHORITY",
                ErrorMessage = "Payment authority is invalid."
            });
        }

        if (state.IsSuccessful is null)
        {
            return Task.FromResult(new PaymentVerificationResult
            {
                Status = PaymentVerificationStatus.Pending,
                ErrorCode = "PAYMENT_NOT_COMPLETED",
                ErrorMessage = "Mock payment has not been completed."
            });
        }

        if (state.IsSuccessful == false)
        {
            return Task.FromResult(new PaymentVerificationResult
            {
                Status = PaymentVerificationStatus.Failed,
                ErrorCode = "PAYMENT_FAILED",
                ErrorMessage = "Mock payment was unsuccessful."
            });
        }

        return Task.FromResult(new PaymentVerificationResult
        {
            Status = PaymentVerificationStatus.Successful,
            VerifiedAmount = state.Amount,
            TransactionId = $"MOCK-TRX-{request.PaymentId:N}",
            ReferenceId = $"MOCK-REF-{request.PaymentId:N}"
        });
    }

    public Task<PaymentVerificationResult> GetPaymentStatusAsync(PaymentStatusRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!PaymentStates.TryGetValue(
                request.Authority,
                out var state))
        {
            return Task.FromResult(new PaymentVerificationResult
            {
                Status = PaymentVerificationStatus.Unknown,
                ErrorCode = "INVALID_AUTHORITY",
                ErrorMessage = "Payment authority was not found."
            });
        }

        if (request.Authority != $"MOCK-{request.PaymentId:N}")
        {
            return Task.FromResult(new PaymentVerificationResult
            {
                Status = PaymentVerificationStatus.Unknown,
                ErrorCode = "INVALID_AUTHORITY",
                ErrorMessage = "Payment authority is invalid."
            });
        }

        if (state.Amount != request.ExpectedAmount)
        {
            return Task.FromResult(new PaymentVerificationResult
            {
                Status = PaymentVerificationStatus.Unknown,
                ErrorCode = "AMOUNT_MISMATCH",
                ErrorMessage = "Payment amount does not match."
            });
        }

        if (state.IsSuccessful == null)
        {
            return Task.FromResult(new PaymentVerificationResult
            {
                Status = PaymentVerificationStatus.Pending,
                ErrorCode = "PAYMENT_NOT_COMPLETED",
                ErrorMessage = "Mock payment has not been completed."
            });
        }

        if (state.IsSuccessful == false)
        {
            return Task.FromResult(new PaymentVerificationResult
            {
                Status = PaymentVerificationStatus.Failed,
                ErrorCode = "PAYMENT_FAILED",
                ErrorMessage = "Mock payment was unsuccessful."
            });
        }

        return Task.FromResult(new PaymentVerificationResult
        {
            Status = PaymentVerificationStatus.Successful,
            VerifiedAmount = state.Amount,
            TransactionId = $"MOCK-TRX-{request.PaymentId:N}",
            ReferenceId = $"MOCK-REF-{request.PaymentId:N}"
        });
    }

    public string GetPaymentUrl(string authority)
    {
        return $"mock://payment/{authority}";
    }
}