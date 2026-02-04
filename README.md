## ⚙️ Paymob Dashboard Configuration Guide

To make this integration work with your personal Paymob account, please follow these steps:

### 1. API Key (Authentication)
* Log in to your [Paymob Dashboard](https://accept.paymob.com/).
* Go to **Settings** -> **Account Info**.
* Copy the **API Key** and paste it into the `ApiKey` field in `appsettings.json`.

### 2. Payment Integration ID
* Go to **Developers** -> **Payment Integrations**.
* Click **Add** to create a new integration (e.g., Online Card).
* After creation, copy the **ID** and paste it into the `IntegrationId` field.

### 3. Iframe ID
* Go to **Developers** -> **Iframes**.
* Create a new Iframe, then copy its **ID** and paste it into the `IframeId` field.

### 4. HMAC Secret
* Go back to **Settings** -> **Account Info**.
* Find the **HMAC Secret** key.
* Copy it and paste it into the `HmacSecret` field to secure your Webhooks.

---

## 🔗 Setting up Callbacks (Webhooks)
To receive payment notifications automatically:
1. Go to your **Payment Integration** settings.
2. In **Transaction processed callback**, add your API URL:  
   `https://your-domain.com/api/Payment/callback`
3. This will allow the system to verify payments using the HMAC logic included in this project.
