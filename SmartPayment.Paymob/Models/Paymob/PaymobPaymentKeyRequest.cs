namespace SmartPayment.Paymob.Models.Paymob
{
    public class PaymobPaymentKeyRequest
    {
        public string auth_token { get; set; }
        public string amount_cents { get; set; }
        public int order_id { get; set; }            // الرقم اللي جالنا من الخطوة 2
        public int integration_id { get; set; }
        public string currency { get; set; } = "EGP";
        public BillingData billing_data { get; set; } // بيانات العميل الإلزامية
    }
}
