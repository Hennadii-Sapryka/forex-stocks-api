namespace shares_currency.DTO
{
    public class InstrumentDto
    {
        public string Id { get; set; }
        public string Symbol { get; set; }
        public string Kind { get; set; }
        public string Description { get; set; }
        public string Currency { get; set; }
        public string BaseCurrency { get; set; }
        public int ContractSize { get; set; }
    }
}
