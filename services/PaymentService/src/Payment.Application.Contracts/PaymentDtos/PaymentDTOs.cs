using System;
using System.Collections.Generic;
using System.Text;

namespace Payment.PaymentDtos
{
    public class PaymentDTOs
    {
        public enum PaymentStatus
        {
            Pending = 0,
            Completed = 1,
            Failed = 2,
            Unspecified = 3
        }
        public record CreatePaymentResultDto
        {
            public string PaymentId { get; init; }
            public string ApprovalUrl { get; init; }
            public PaymentStatus Status { get; init; }
        }

        public record CapturePaymentResultDto
        {
            public string PaymentId { get; init; }
            public PaymentStatus Status { get; init; }
            public string? FailureReason { get; init; }
        }
    }
}
