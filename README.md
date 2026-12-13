# Woody English — Telegram Bot for Learning English 🐳

**Woody English** ([@woody_eng_bot](https://t.me/woody_eng_bot)) is a Telegram bot built with **ASP.NET Core 9** that helps users expand their English vocabulary through daily scheduled lessons and interactive mini-quizzes.

## ✨ Features
* **Daily Scheduled Broadcasts:** Automatically sends new English words, usage examples, and translations every morning using a custom `BackgroundService`.
* **Interactive Quizzes:** Supports inline keyboard callbacks to test vocabulary retention right inside the chat.
* **Webhook Architecture:** Runs as an ASP.NET Core web service receiving real-time updates from Telegram over HTTPS.
* **Persistent Storage:** Stores subscribed chat IDs and user data in a **SQLite** database via **Entity Framework Core**.

## 🛠 Tech Stack
* **Language & Framework:** C#, .NET 9, ASP.NET Core (Minimal APIs / Webhooks)
* **Telegram Integration:** `Telegram.Bot`
* **Database & ORM:** SQLite, Entity Framework Core
* **Background Processing:** `IHostedService` / `BackgroundService` with `IServiceScopeFactory`
* **Hosting & Monitoring:** MonsterASP.NET (IIS, Let's Encrypt SSL), Git Deploy, UptimeRobot

## 🚀 Getting Started

### Prerequisites
* [.NET 9 SDK](https://microsoft.com)
* A Telegram Bot Token from [@BotFather](https://t.me)
* A public HTTPS URL for the webhook (e.g., via ngrok for local testing or a cloud host)

### Local Setup
1. **Clone the repository:**
   ```bash
   git clone https://github.com/nastyushka26/web_telegram_bot
   cd web_telegram_bot
   ```

2. **Configure environment variables:**
   Set your Telegram Bot token in your environment or `appsettings.Development.json`:
   ```bash
   export BOT_TOKEN="your_telegram_bot_token"
   ```
   *(Adjust the variable name if your configuration uses a custom key).*

3. **Run the application:**
   ```bash
   dotnet run
   ```
   The SQLite database will be initialized automatically on startup, and the webhook will be registered with Telegram API.

## 📌 Endpoints
* `POST /bot` *(or your configured webhook route)* — handles incoming Telegram `Update` payloads.
* `GET /` — health-check endpoint used for uptime monitoring.
