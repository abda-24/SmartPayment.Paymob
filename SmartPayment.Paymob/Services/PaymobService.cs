using Microsoft.Extensions.Options;
using SmartPayment.Paymob.Models;
using SmartPayment.Paymob.Models.Interfaces;
using SmartPayment.Paymob.Models.Paymob;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;

namespace SmartPayment.Paymob.Infrastructure.Services
{
    public class PaymobService : IPaymobService
    {
        private readonly HttpClient _httpClient;
        private readonly PaymobSettings _settings;

        public PaymobService(HttpClient httpClient, IOptions<PaymobSettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
        }

        public async Task<string> GetPaymentTokenAsync(decimal amount)
        {
            // =========================
            // 1️⃣ AUTHENTICATION
            // =========================
            var authResponse = await _httpClient.PostAsJsonAsync(
                "https://accept.paymob.com/api/auth/tokens",
                new { api_key = _settings.ApiKey }
            );

            if (!authResponse.IsSuccessStatusCode)
                throw new Exception("Paymob Authentication Failed");

            var authData = await authResponse.Content.ReadFromJsonAsync<PaymobAuthResponse>();

            // =========================
            // 2️⃣ CREATE ORDER
            // =========================
            var orderResponse = await _httpClient.PostAsJsonAsync(
                "https://accept.paymob.com/api/ecommerce/orders",
                new
                {
                    auth_token = authData.token,
                    delivery_needed = "false",
                    amount_cents = (amount * 100).ToString("0"),
                    currency = "EGP",
                    items = new[]
                    {
                        new
                        {
                            name = "Payment Item",
                            amount_cents = (amount * 100).ToString("0"),
                            quantity = "1"
                        }
                    }
                }
            );

            if (!orderResponse.IsSuccessStatusCode)
                throw new Exception("Paymob Order Creation Failed");

            var orderData = await orderResponse.Content.ReadFromJsonAsync<PaymobOrderResponse>();

            // =========================
            // 3️⃣ PAYMENT KEY
            // =========================
            var paymentKeyResponse = await _httpClient.PostAsJsonAsync(
                "https://accept.paymob.com/api/acceptance/payment_keys",
                new
                {
                    auth_token = authData.token,
                    amount_cents = (amount * 100).ToString("0"),
                    expiration = 3600,
                    order_id = orderData.id,
                    billing_data = new
                    {
                        apartment = "NA",
                        email = "abdullah@example.com",
                        floor = "NA",
                        first_name = "Abdullah",
                        street = "NA",
                        building = "NA",
                        phone_number = "201026568617",
                        shipping_method = "NA",
                        postal_code = "NA",
                        city = "Cairo",
                        country = "EGY",
                        last_name = "Elbanna",
                        state = "Cairo"
                    },
                    currency = "EGP",
                    integration_id = _settings.IntegrationId
                }
            );

            if (!paymentKeyResponse.IsSuccessStatusCode)
            {
                var error = await paymentKeyResponse.Content.ReadAsStringAsync();
                throw new Exception($"Paymob Error: {error}");
            }

            var paymentKeyData =
                await paymentKeyResponse.Content.ReadFromJsonAsync<PaymobPaymentKeyResponse>();

            return paymentKeyData.token;
        }

        public bool ValidateWebhookHmac(string hmac, PaymobWebhookResponse data)
        {
            throw new NotImplementedException();
        }

        // =========================
        // 4️⃣ HMAC VALIDATION
        // =========================

    }
}
