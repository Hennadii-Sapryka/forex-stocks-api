using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shares_currency.DB;
using shares_currency.Services;
using shares_currency.Websockets_API;
using System.Net.WebSockets;
using System.Text;
using Websocket.Client;

namespace shares_currency.Rest_API
{
    [ApiController]
    [Route("[controller]")]
    public class HistoricalDataController : ControllerBase
    {
        private readonly WebsocketClientAPI _wsClient;
        private readonly AppDbContext _context;

        public HistoricalDataController(WebsocketClientAPI ws, AppDbContext context)
        {
            _wsClient = ws;
            _context = context;
        }
        [HttpGet("GetCurrencyPairs")]
        public async Task<IActionResult> GetCurrency()
        {
            var instruments = await _context.Instruments
                .Where(x => x.Kind == "forex")
                .ToListAsync();
            return Ok(instruments);
        }

        [HttpGet("GetStocks")]
        public async Task<IActionResult> GetStocks()
        {
            var instruments = await _context.Instruments
                .Where(x => x.Kind == "stock")
                .ToListAsync();
            return Ok(instruments);
        }

        [HttpPost("subscribe/{instrumentId}")]
        public async Task<IActionResult> Subscribe(string instrumentId)
        {
            await _wsClient.ChangeSubscription(instrumentId);

            return Ok(new { message = $"Subscribed to {instrumentId}" });
        }

    }
}
