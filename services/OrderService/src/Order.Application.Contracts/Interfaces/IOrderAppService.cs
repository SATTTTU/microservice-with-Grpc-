using Order.DTOs;
using OrderProto;
using System.Threading.Tasks;

namespace OrderServiceApp.Services
{
    public interface IOrderAppService
    {
        Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request);

        Task<GetOrderResponse> GetOrderAsync(GetOrderRequest request);

        Task<UpdateOrderStatusResponse> UpdateOrderStatusAsync(UpdateOrderStatusRequest request);
        Task<CapturePaymentResultDto> CapturePaymentAsync(
         string token);


    }
}
