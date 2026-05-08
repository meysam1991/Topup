 

namespace Topup.Domain.Enums
{
    public enum TransactionState
    {
        Initiated,           // تراکنش ایجاد شده
        Authorized,          // خرید توسط سوئیچ تأیید شده
        Completed,           // شارژ موفق و تأیید نهایی
        Failed,              // خطا - نیاز به برگشت وجه نیست
        Failed_NeedReversal, // خطا - نیاز به برگشت وجه دارد
        Reversed,            // برگشت وجه انجام شده
        DeadLetter           // نیاز به بررسی دستی
    }
}
