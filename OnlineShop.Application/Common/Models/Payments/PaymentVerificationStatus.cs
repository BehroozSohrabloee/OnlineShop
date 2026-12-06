namespace OnlineShop.Application.Common.Models.Payments;

public enum PaymentVerificationStatus
{
    // نتیجه هنوز مشخص نیست
    Unknown = 0,

    // پرداخت هنوز در جریان است
    Pending = 1,

    // پرداخت قطعاً ناموفق بوده است
    Failed = 2,

    // پرداخت با موفقیت تأیید شده است
    Successful = 3
}