using MediatR;

namespace OnlineShop.Application.Features.Payments.InitiatePayment;

public class InitiatePaymentCommand : IRequest<InitiatePaymentResponse>
{
    public Guid OrderId { get; set; }

    // این مقدار از تنظیمات سرور تأمین می‌شود،
    // نه از درخواست ارسالی مشتری.
    public string CallbackUrl { get; set; } = null!;

    public int ExpirationMinutes { get; set; }
}