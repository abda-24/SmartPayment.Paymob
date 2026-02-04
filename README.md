# 💳 Paymob Integration Hub (.NET 8 API)

A professional, production-ready backend implementation for **Paymob** payment gateway integration. This project provides a secure and structured way to handle online payments using .NET 8.

---

## 🚀 Key Features

* **Secure Authentication**: Automated handshake with Paymob API to obtain session tokens.
* **Order Registration**: Seamless creation of e-commerce orders.
* **Payment Key Generation**: Secure generation of transaction tokens for Iframe redirection.
* **HMAC Security**: Advanced SHA512 validation for Webhooks to prevent fraudulent transactions.
* **Clean Architecture**: Built with a service-based pattern for easy maintenance and scalability.

---

## ⚙️ Paymob Dashboard Setup Guide

To make this integration work with your account, follow these steps in your [Paymob Dashboard](https://accept.paymob.com/):

### 1️⃣ Obtain API Key
* Go to **Settings** -> **Account Info**.
* Copy the **API Key** and paste it into `ApiKey` in `appsettings.json`.

### 2️⃣ Payment Integration ID
* Go to **Developers** -> **Payment Integrations**.
* Add a new integration (Online Card).
* Copy the **ID** and paste it into `IntegrationId` in `appsettings.json`.

### 3️⃣ Iframe ID
* Go to **Developers** -> **Iframes**.
* Create a new Iframe, copy its **ID**, and paste it into `IframeId` in `appsettings.json`.

### 4️⃣ HMAC Secret
* Go to **Settings** -> **Account Info**.
* Copy the **HMAC Secret** and paste it into `HmacSecret` in `appsettings.json`.

---

## 🛠️ Configuration Example

Update your `appsettings.json` file as follows:

```json
{
  "PaymobSettings": {
    "ApiKey": "YOUR_API_KEY_HERE",
    "IntegrationId": 123456,
    "IframeId": 78910,
    "HmacSecret": "YOUR_HMAC_SECRET_HERE"
  }
}
