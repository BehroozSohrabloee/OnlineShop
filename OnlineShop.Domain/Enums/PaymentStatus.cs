namespace OnlineShop.Domain.Enums;

public enum PaymentStatus
{
    //پرداخت ایجاد شده ولی هنوز شروع نشده است
    Pending = 1,
    
    //کاربر به درگاه منتقل شده و پرداخت در جریان است
    Processing = 2,
    
    //پرداخت توسط سرور تأیید شده است
    Successful = 3,
    
    //پرداخت ناموفق بوده است
    Failed = 4,
    
    //پرداخت لغو شده است
    Cancelled = 5,
    
    //مبلغ پرداختی بازگردانده شده است
    Refunded = 6
}