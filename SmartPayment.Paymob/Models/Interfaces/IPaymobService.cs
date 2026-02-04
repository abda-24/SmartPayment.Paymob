using SmartPayment.Paymob.Models.Paymob;

namespace SmartPayment.Paymob.Models.Interfaces
{
    public interface IPaymobService
    {
        Task<string> GetPaymentTokenAsync(decimal amount);

        // ميثود للتأكد إن بيانات الـ Webhook سليمة
        bool ValidateWebhookHmac(string hmac, PaymobWebhookResponse data);
    }
}
