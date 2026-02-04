namespace SmartPayment.Paymob.Models.Paymob
{
    public class PaymobWebhookResponse
    {
        public TransactionData obj { get; set; } 
        public string type { get; set; }
    }
}
