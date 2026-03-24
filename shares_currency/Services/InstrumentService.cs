using Microsoft.EntityFrameworkCore;
using shares_currency.DB;
using shares_currency.DTO;
using shares_currency.Entities;
using shares_currency.Interfaces;
using System.Text.Json;

namespace shares_currency.Services
{
    public class InstrumentService: IInstrumentService
    {
        private readonly AppDbContext _context;
        public InstrumentService(AppDbContext context)=>
            _context = context;
        public async Task<bool> HasDataAsync()=>
            await _context.Instruments.AnyAsync();

        public async Task SaveInstrumentsAsync(List<InstrumentDto> dtos)
        {
            var existingIds = await _context.Instruments
                .Select(x => x.Id)
                .ToListAsync();

            var entities = dtos
                .Where(x => !existingIds.Contains(Guid.Parse(x.Id)))
                .Select(x => new Instrument
                {
                    Id = Guid.Parse(x.Id),
                    Symbol = x.Symbol,
                    Kind = x.Kind,
                    Description = x.Description,
                    Currency = x.Currency,
                    BaseCurrency = x.BaseCurrency,
                    ContractSize = x.ContractSize
                })
                .ToList();

            await _context.Instruments.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }

        public async Task<List<string>> GetActiveInstrumentsAsync()
        {
            return await _context.Instruments
                .Select(x => x.Symbol)
                .ToListAsync();
        }
        public class InstrumentParser : IInstrumentParser
        {
            public List<InstrumentDto> Parse(string jsonContent)
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true
                };
                var root = JsonSerializer.Deserialize<RootResponse>(jsonContent, options);
                return root?.Data ?? new List<InstrumentDto>();
            }
        }
    }
}
