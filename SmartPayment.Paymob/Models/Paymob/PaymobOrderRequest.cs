
namespace SmartPayment.Paymob.Models.Paymob
{
    public class PaymobOrderRequest
    {
        public string auth_token { get; set; }       
        public string amount_cents { get; set; }    
        public string currency { get; set; } = "EGP";
        public string delivery_needed { get; set; } = "false";
        public List<object> items { get; set; } = new List<object>();
    }
}
