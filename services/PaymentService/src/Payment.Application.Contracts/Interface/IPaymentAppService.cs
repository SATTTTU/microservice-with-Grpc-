using System.Threading.Tasks;
using static Payment.PaymentDtos.PaymentDTOs;

namespace Payment.Application.Contracts
{
    public interface IPaymentAppService
    {
        Task<CreatePaymentResultDto> CreatePaymentAsync(
            decimal amount,
            string currency,
            string returnUrl,
            string cancelUrl,
            string idempotencyKey);

        Task<CapturePaymentResultDto> CapturePaymentAsync(
            string token);
    }
}
