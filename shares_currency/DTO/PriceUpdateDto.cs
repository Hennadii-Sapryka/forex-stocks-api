namespace shares_currency.DTO
{
    public class PriceUpdateDto
    {
        public string Instrument { get; set; }
        public decimal Price { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
