using System;
using Volo.Abp.Domain.Entities;

namespace Payment.Domain.Entities
{
    public enum PaymentStatus
    {
        Pending = 0,
        Completed = 1,
        Failed = 2,
        Refunded = 3
    }

    public class Payments : AggregateRoot<Guid>
    {
        public decimal Amount { get; protected set; }
        public string Currency { get; protected set; } = default!;
        public PaymentStatus Status { get; protected set; }
        public DateTime CreatedAt { get; protected set; }
        public DateTime? CompletedAt { get; protected set; }

        public string ExternalPaymentId { get; protected set; } = default!;
        public string? FailureReason { get; protected set; }

        protected Payments() { }

        public Payments(Guid id, decimal amount, string currency)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            if (string.IsNullOrWhiteSpace(currency))
                throw new ArgumentException("Currency is required");

            Id = id;
            Amount = amount;
            Currency = currency;
            Status = PaymentStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public void AttachExternalPayment(string externalPaymentId)
        {
            if (string.IsNullOrWhiteSpace(externalPaymentId))
                throw new ArgumentException("External payment id is required");

            if (!string.IsNullOrEmpty(ExternalPaymentId))
                throw new InvalidOperationException(
                    "External payment id is already attached.");

            ExternalPaymentId = externalPaymentId;
        }

        public void MarkCompleted()
        {
            if (Status != PaymentStatus.Pending)
                throw new InvalidOperationException(
                    "Only pending payments can be completed.");

            Status = PaymentStatus.Completed;
            CompletedAt = DateTime.UtcNow;
            FailureReason = null;
        }

        public void MarkFailed(string? reason = null)
        {
            if (Status == PaymentStatus.Completed)
                throw new InvalidOperationException(
                    "Completed payments cannot be failed.");

            Status = PaymentStatus.Failed;
            FailureReason = reason;
        }
    }
}
