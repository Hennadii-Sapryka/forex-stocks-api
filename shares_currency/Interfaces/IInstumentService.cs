using shares_currency.DTO;

namespace shares_currency.Interfaces
{
    public interface IInstrumentService
    {
        Task SaveInstrumentsAsync(List<InstrumentDto> dtos);
        Task<bool> HasDataAsync();
        Task<List<string>> GetActiveInstrumentsAsync();
    }
}
