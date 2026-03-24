using shares_currency.Interfaces;

namespace shares_currency.Services
{
    public class InstrumentApiService : IInstrumentApiService
    {
        private readonly HttpClient _httpClient;

        public InstrumentApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetInstrumentsJsonAsync()
        {
            var url = "https://platform.fintacharts.com/api/instruments/v1/instruments";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
