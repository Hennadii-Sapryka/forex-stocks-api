namespace shares_currency.Interfaces
{
    public interface IInstrumentApiService
    {
        Task<string> GetInstrumentsJsonAsync();
    }
}
