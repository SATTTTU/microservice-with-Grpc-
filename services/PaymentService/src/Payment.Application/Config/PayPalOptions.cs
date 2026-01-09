namespace Payment.Application.Config
{
    public class PayPalOptions
    {
        public string ClientId { get; set; } = default!;
        public string ClientSecret { get; set; } = default!;
        public string Mode { get; set; } = "Sandbox";
    }
}
