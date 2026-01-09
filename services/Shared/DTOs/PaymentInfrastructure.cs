using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class PayPalCreateOrderResult
    {
        public string ExternalPaymentId { get; set; }
        public string ApprovalUrl { get; set; }
    }
    public class PayPalCaptureResult
    {
        public string Status { get; set; }
        public string FailureReason { get; set; }
    }


}
