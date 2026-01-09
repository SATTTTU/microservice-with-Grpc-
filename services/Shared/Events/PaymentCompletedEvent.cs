namespace Shared.Events
{
    public class PaymentCompletedEvent
    {
        public string PaymentId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public DateTime CompletedAt { get; set; }
    }
}
