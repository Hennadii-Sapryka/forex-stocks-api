using Microsoft.Extensions.Options;
using shares_currency.DTO;
using System.Text.Json;

namespace shares_currency.Services
{
    public class WebSocketService
    {
        private readonly WebSocketSubscriptionOptions _options;
        public WebSocketService(IOptions<WebSocketSubscriptionOptions> options) =>
            _options = options.Value;

        public string GetSubscribeJson() =>
            JsonSerializer.Serialize(_options);

        public WebSocketSubscriptionOptions ChangetSubscribeJson(string newInstrumentId)
        {
            _options.InstrumentId = newInstrumentId;
           return _options;
        }
    }
}
