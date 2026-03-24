using shares_currency.DTO;

namespace shares_currency.Interfaces
{
    public interface IInstrumentParser
    {
        List<InstrumentDto> Parse(string jsonContent);
    }
}
