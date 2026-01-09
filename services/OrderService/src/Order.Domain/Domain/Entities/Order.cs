using System;
using Volo.Abp;

namespace Order.Domain.Entities
{
    public enum OrderStatus
    {
        Unspecified = 0,
        Pending = 1,
        Paid = 2,
        Failed = 3,
        Cancelled = 4,
        Completed = 5
    }

    public enum Currency
    {
        Unspecified = 0,
        USD = 1,
        EUR = 2,
        GBP = 3,
        JPY = 4,
        AUD = 5
    }

    public class Orders
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public long Amount { get; set; } // cents
        public Currency Currency { get; set; } = Currency.USD;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string PaymentId { get; set; }
        public string ApprovedUrl { get; set; }

        public void SetPaymentId(string paymentId)
        {
            if (string.IsNullOrWhiteSpace(paymentId))
            {
                throw new BusinessException("PAYMENT_ID_INVALID");
            }

            PaymentId = paymentId;
        }
        public void SetApprovalUrl(string approvalUrl)
        {
            if (string.IsNullOrWhiteSpace(approvalUrl))
                throw new ArgumentException("ApprovalUrl cannot be empty");

            ApprovedUrl = approvalUrl;
        }

    }
}
