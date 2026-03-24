using Microsoft.AspNetCore.Mvc;
using shares_currency.Interfaces;

namespace shares_currency.Rest_API
{
    [ApiController]
    [Route("api/prices")]
    public class PricesController : ControllerBase
    {
        private readonly IPriceCache _cache;

        public PricesController(IPriceCache cache)
        {
            _cache = cache;
        }

        [HttpGet("{instrumentId}")]
        public IActionResult Get(string instrument)
        {
            var price = _cache.Get(instrument);

            if (price == null)
                return NotFound("Need to change a subscription");

            return Ok(price);
        }
    }
}
