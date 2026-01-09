using System;
using System.Collections.Generic;
using System.Text;

namespace Order.DTOs
{
    public class CreateOrderDto
    {
        public int UserId { get; set; }
        public long Amount { get; set; }
        public string Currency { get; set; } = "USD";
    }

    public class CapturePaymentDto
    {
        public string Token { get; set; } = string.Empty;
        public string ExternalPaymentId { get; set; }
    }
    public class CapturePaymentResultDto
    {
        public string PaymentId { get; set; } = default!;
        public string Status { get; set; } = default!;
        public string? FailureReason { get; set; }
    }
}
