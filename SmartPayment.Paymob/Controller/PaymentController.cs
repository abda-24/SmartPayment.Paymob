using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SmartPayment.Paymob.Models; // تأكد من الـ Namespace الخاص بـ PaymobSettings
using SmartPayment.Paymob.Models.Interfaces;
using SmartPayment.Paymob.Models.Paymob;

namespace SmartPayment.Paymob.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymobService _paymobService;
        private readonly PaymobSettings _settings;

        // بنحقن الـ Options هنا عشان نقرأ الـ IframeId ديناميكياً
        public PaymentController(IPaymobService paymobService, IOptions<PaymobSettings> settings)
        {
            _paymobService = paymobService;
            _settings = settings.Value;
        }

        [HttpPost("pay")]
        public async Task<IActionResult> Pay([FromBody] decimal amount)
        {
            try
            {
                // 1. بنجيب التوكن من السيرفيس
                var token = await _paymobService.GetPaymentTokenAsync(amount);

                // 2. بنستخدم الـ IframeId من الإعدادات بدلاً من الرقم الثابت
                var paymentUrl = $"https://accept.paymob.com/api/acceptance/iframes/{_settings.IframeId}?payment_token={token}";

                return Ok(new { url = paymentUrl });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}