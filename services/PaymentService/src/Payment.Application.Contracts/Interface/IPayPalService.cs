using Shared.DTOs;
using System.Threading.Tasks;

public interface IPayPalService
{
    Task<PayPalCreateOrderResult> CreateOrderAsync(
        decimal amount,
        string currency,
        string returnUrl,
        string cancelUrl);

    Task<PayPalCaptureResult> CaptureOrderAsync(
        string externalPaymentId);
}
