

# Forex WebSocket API

Проект **Forex WebSocket API** — це сервіс на .NET 7, який підключається до реального WebSocket-потоку валютних пар, зберігає останні ціни в кеш і надає REST API для отримання актуальних значень.

---

## 🛠 Технології

- .NET 7 (C# 11)  
- ASP.NET Core Web API  
- WebSocket Client (`System.Net.WebSockets`)  
- BackgroundService для постійного отримання даних  
- Swagger для тестування API  
- ConcurrentDictionary як кеш останніх цін  
- Docker для контейнеризації  
-	SQLite база даних

---

## ⚡ Особливості

- Підключення до WebSocket реального провайдера (`fintacharts.com`)  
- Авто-перепідключення при розриві з’єднання  
- Авто-підписка на валютну пару  
- REST API для отримання останніх цін  
- Можливість змінювати підписку на іншу валютну пару через Swagger  

---

## 🚀 Запуск проекту через Docker

1. Склонуй репозиторій:

```bash
git clone https://github.com/yourusername/forex-websocket-api.git
cd forex-websocket-api
2.	Побудуй Docker образ: 
docker build -t forex-api .
3.	Запусти контейнер: 
docker run -d -p 5000:5000 --name forex-api forex-api
4.	Відкрий Swagger для тестування API: 
http://localhost:5000/swagger/index.html
________________________________________
📌 REST endpoints
1. Отримати останню ціну по валютній парі
GET /api/prices/{instrumentId}
Параметри:
•	instrumentId — ID валютної пари (наприклад, 019cfb9b-5b99-7a75-98dd-148f327f3d6c) 
Приклад відповіді:
{
  "Instrument": "019cfb9b-5b99-7a75-98dd-148f327f3d6c",
  "Price": 0.9876,
  "Timestamp": "2026-03-24T10:15:22Z"
}
________________________________________
2. Змінити підписку на нову валютну пару
POST /api/prices/subscribe/{instrumentId}
Параметри:
•	instrumentId — ID нової валютної пари 
Приклад відповіді:
{
  "message": "Subscribed to EUR_USD"
}
🔹 Після виклику WebSocket перепідпишеться на нову валютну пару, і кеш буде оновлюватися тільки для неї.
________________________________________
🔧 Налаштування проекту
1.	Відредагуй appsettings.json: (кастомні)
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },

  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=DataSource/app.db"
  },

  "WebSocketSubscription": {
    "type": "l1-subscription",
    "instrumentId": "019cfb9b-5b99-7a75-98dd-148f327f3d6c",
    "provider": "oanda",
    "subscribe": true,
    "kinds": [
      "ask",
      "bid",
      "last"
    ]
  }
}
2.	За потреби зміни порт у Dockerfile або docker run. 
________________________________________
💡 Рекомендації
•	Для тестів використовуйте Swagger UI (/swagger/index.html) 
•	Не забувайте, що WebSocket дозволяє лише одну активну підписку на один інструмент. Для зміни валютної пари використовуйте ендпойнт POST /subscribe/{instrumentId} 
•	Якщо WebSocket з’єднання обривається, BackgroundService автоматично відновлює його 
________________________________________
⚙️ Dockerfile 
# Build
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

COPY *.csproj ./
RUN dotnet restore

COPY . ./
RUN dotnet publish -c Release -o /app

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:7.0
WORKDIR /app

COPY --from=build /app .

EXPOSE 80

ENTRYPOINT ["dotnet", "shares_currency.dll"]
________________________________________


