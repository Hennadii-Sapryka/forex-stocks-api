using shares_currency.DTO;
using shares_currency.Interfaces;
using System.Collections.Concurrent;

namespace shares_currency.Entities
{
    public class PriceCache : IPriceCache
    {
        private readonly ConcurrentDictionary<string, PriceUpdateDto> _prices = new();

        public void Update(PriceUpdateDto dto)
        {
            _prices[dto.Instrument] = dto;
        }

        public PriceUpdateDto Get(string instrument)
        {
            _prices.TryGetValue(instrument, out var price);
            return price;
        }
    }
}
