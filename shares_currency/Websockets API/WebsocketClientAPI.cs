using Microsoft.AspNetCore.Mvc;
using shares_currency.DTO;
using shares_currency.Interfaces;
using shares_currency.Services;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace shares_currency.Websockets_API
{
    public class WebsocketClientAPI : BackgroundService
    {
        readonly WebSocketService _wsService;
        private readonly IPriceCache _cache;
        readonly ClientWebSocket _socket = new();
        public WebsocketClientAPI([FromServices] WebSocketService wsService, IPriceCache cache)
        {
            _wsService = wsService;
            _cache = cache;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await _socket.ConnectAsync(
                new Uri("wss://platform.fintacharts.com/api/streaming/ws/v1/realtime?token=PASSWORD"), stoppingToken);

            Console.WriteLine("Connected");

            var subscribeJson = _wsService.GetSubscribeJson().ToLower();

            var bytes = Encoding.UTF8.GetBytes(subscribeJson);

            await _socket.SendAsync(bytes, WebSocketMessageType.Text, true, stoppingToken);

            var buffer = new byte[4096];

            while (_socket.State == WebSocketState.Open && !stoppingToken.IsCancellationRequested)
            {
                var result = await _socket.ReceiveAsync(buffer, stoppingToken);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    Console.WriteLine("Connection closed");
                    break;
                }

                var message = Encoding.UTF8.GetString(buffer, 0, result.Count);

                var dto = Parse(message);
                if (dto != null)
                {
                    _cache.Update(dto);
                    Console.WriteLine($"{dto.Instrument} {dto.Price}");
                }

                var doc = JsonDocument.Parse(message);

                var pretty = JsonSerializer.Serialize(doc, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                Console.WriteLine(pretty);
            }
            await Task.Delay(2000, stoppingToken);

        }

        private PriceUpdateDto? Parse(string message)
        {
            var doc = JsonDocument.Parse(message);
            var root = doc.RootElement;

            if (!root.TryGetProperty("type", out var typeProp))
                return null;

            var type = typeProp.GetString();

            if (type != "l1-update")
                return null;

            var instrumentId = root.GetProperty("instrumentId").GetString();

            var ask = root.GetProperty("ask");

            var price = ask.GetProperty("price").GetDecimal();
            var timestamp = ask.GetProperty("timestamp").GetDateTime();

            return new PriceUpdateDto
            {
                Instrument = instrumentId,
                Price = price,
                Timestamp = timestamp
            };
        }

        public async Task ChangeSubscription(string newInstrumentId)
        {
            var sub = _wsService.ChangetSubscribeJson(newInstrumentId);
            string json = JsonSerializer.Serialize(sub).ToLower();

            await _socket.SendAsync(
                Encoding.UTF8.GetBytes(json),
                WebSocketMessageType.Text,
                true,
                CancellationToken.None);
        }
    }
}