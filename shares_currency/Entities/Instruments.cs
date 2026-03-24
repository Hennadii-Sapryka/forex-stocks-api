using shares_currency.DTO;

namespace shares_currency.Entities
{
    public class Instrument
    {
        public Guid Id { get; set; }
        public string? Symbol { get; set; }
        public string? Kind { get; set; }
        public string? Description { get; set; }
        public decimal TickSize { get; set; } = decimal.MaxValue;
        public string? Currency { get; set; }
        public string? BaseCurrency { get; set; }
        public int? ContractSize { get; set; }
    }
    public class RootResponse
    {
        public Paging Paging { get; set; }
        public List<InstrumentDto> Data { get; set; }
    }
    public class Paging
    {
        public int Page { get; set; }
        public int Pages { get; set; }
        public int Items { get; set; }
    }
}
