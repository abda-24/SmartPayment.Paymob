# 💳 Paymob Integration Hub (.NET 8 API)

A professional, production-ready backend implementation for **Paymob** payment gateway integration. This project demonstrates a clean architecture approach to handling online payments, order registration, and secure webhook validation.

---

## 🚀 Key Features

* **Secure Authentication**: Automated handshake with Paymob servers to obtain Bearer tokens.
* **Dynamic Order Registration**: Seamless creation of e-commerce orders with itemized billing.
* **Payment Key Generation**: Secure generation of transaction tokens for Iframe integration.
* **HMAC Security**: Advanced SHA512 validation for Webhooks to prevent payment spoofing.
* **Structured Logging**: Detailed request/response logging for easy debugging.

---

## 🛠️ Tech Stack

* **Framework**: .NET 8 Web API
* **Client**: HttpClient Factory for optimized API calls
* **Design Pattern**: Interface-based Service Pattern (Dependency Injection)
* **Documentation**: Swagger UI for interactive API testing

---

## ⚙️ Configuration

To get started, update your `appsettings.json` with your Paymob credentials:

```json
{
  "PaymobSettings": {
    "ApiKey": "YOUR_API_KEY",
    "IntegrationId": 000000,
    "IframeId": 000000,
    "HmacSecret": "YOUR_HMAC_SECRET"
  }
}
