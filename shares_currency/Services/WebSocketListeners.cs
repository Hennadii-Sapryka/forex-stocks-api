using shares_currency.DTO;
using shares_currency.Interfaces;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace shares_currency.Services
{
    public class PriceWebSocketService
    {
        private readonly IPriceCache _cache;
        private readonly IInstrumentService _instrumentService;
        private readonly ClientWebSocket _socket = new();

        public PriceWebSocketService(
            IPriceCache cache,
            IInstrumentService instrumentService)
        {
            _cache = cache;
            _instrumentService = instrumentService;
        }

        public async Task StartAsync()
        {
            var activeInstruments = await _instrumentService.GetActiveInstrumentsAsync();

            while (true)
            {
                var message = await ReceiveMessage();

                var dto = Parse(message);

                if (activeInstruments.Contains(dto.Instrument))
                {
                    _cache.Update(dto);
                }
            }
        }

        private async Task<string> ReceiveMessage()
        {
            var buffer = new ArraySegment<byte>(new byte[4096]);
            using var ms = new MemoryStream();

            WebSocketReceiveResult result;

            do
            {
                result = await _socket.ReceiveAsync(buffer, CancellationToken.None);
                ms.Write(buffer.Array, buffer.Offset, result.Count);
            }
            while (!result.EndOfMessage);

            return Encoding.UTF8.GetString(ms.ToArray());
        }

        private PriceUpdateDto Parse(string message)
        {
            var doc = JsonDocument.Parse(message);
            var root = doc.RootElement;

            var instrument = root.GetProperty("instrumentId").GetString();

            var ask = root.GetProperty("ask");

            var price = ask.GetProperty("price").GetDecimal();
            var timestamp = ask.GetProperty("timestamp").GetDateTime();

            return new PriceUpdateDto
            {
                Instrument = instrument,
                Price = price,
                Timestamp = timestamp
            };
        }
    }
}
