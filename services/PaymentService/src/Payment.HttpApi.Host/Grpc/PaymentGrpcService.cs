using Grpc.Core;
using Payment.Application.Contracts;
using Payment.Application.Mappers;
using PaymentProto;
using System;
using System.Threading.Tasks;
using Volo.Abp;
using static PaymentProto.PaymentService;

namespace Payment.Grpc.Services
{
    public sealed class PaymentGrpcService : PaymentServiceBase
    {
        private readonly IPaymentAppService _paymentAppService;

        public PaymentGrpcService(
            IPaymentAppService paymentAppService)
        {
            _paymentAppService = paymentAppService;
        }

        public override async Task<CreatePaymentResponse> CreatePayment(
       CreatePaymentRequest request,
       ServerCallContext context)
        {
            try
            {
                var amount = request.AmountMinor / 100m;

                if (amount <= 0)
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Amount must be > 0"));

                var currency = request.Currency.ToUpperInvariant();

                var result = await _paymentAppService.CreatePaymentAsync(
                    amount,
                    currency,
                    request.ReturnUrl,
                    request.CancelUrl,
                    request.IdempotencyKey);
                if (string.IsNullOrWhiteSpace(request.ReturnUrl))
                    throw new BusinessException("RETURN_URL_REQUIRED");

                if (string.IsNullOrWhiteSpace(request.CancelUrl))
                    throw new BusinessException("CANCEL_URL_REQUIRED");


                return PaymentGrpcMapper.ToGrpc(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex); // TEMPORARY
                throw;
            }
        }


        public override async Task<CapturePaymentResponse> CapturePayment(
            CapturePaymentRequest request,
            ServerCallContext context)
        {
            var result = await _paymentAppService.CapturePaymentAsync(
                request.Token);

            return PaymentGrpcMapper.ToGrpc(result);
        }

    }
}
