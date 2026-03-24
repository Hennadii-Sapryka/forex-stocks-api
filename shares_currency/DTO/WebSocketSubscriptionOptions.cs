namespace shares_currency.DTO
{
    public class WebSocketSubscriptionOptions
    {
        public string? Type { get; set; }
        public string? InstrumentId { get; set; }
        public string? Provider { get; set; }
        public bool? Subscribe { get; set; }
        public string[]? Kinds { get; set; }
    }
}
