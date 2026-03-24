using shares_currency.DTO;

namespace shares_currency.Interfaces
{
    public interface IPriceCache
    {
        void Update(PriceUpdateDto dto);
        PriceUpdateDto Get(string instrument);
    }
}
