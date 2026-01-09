using Payment.Application.Contracts;
using Payment.Application.Mappers;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using shared.Messaging;
using Shared.Events;
using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;
using static Payment.PaymentDtos.PaymentDTOs;

namespace Payment.Application
{
    public class PaymentAppService : ApplicationService,IPaymentAppService
    {
        private readonly IPaymentRepository _repo;
        private readonly IPayPalService _payPalService;
        private readonly RabbitMqPublisher _publisher;

        public PaymentAppService(
            IPaymentRepository repo,
            IPayPalService payPalService,
            RabbitMqPublisher publisher)
        {
            _repo = repo;
            _payPalService = payPalService;
            _publisher = publisher;
        }

        public async Task<CreatePaymentResultDto> CreatePaymentAsync(
            decimal amount,
            string currency,
            string returnUrl,
            string cancelUrl,
            string idempotencyKey)
        {
            // 1. Create PayPal order
            var payPalResult = await _payPalService.CreateOrderAsync(
                amount,
                currency,
                returnUrl,
                cancelUrl);

            // 2. Create domain aggregate
            var payment = new Payments(
                Guid.NewGuid(),
                amount,
                currency);

            payment.AttachExternalPayment(
                payPalResult.ExternalPaymentId);

            // 3. Persist
            await _repo.InsertAsync(payment);

            // 4. Return DTO
            return PaymentMapper.ToCreateResultDto(payment) with { ApprovalUrl = payPalResult.ApprovalUrl };
        }

        public async Task<CapturePaymentResultDto> CapturePaymentAsync(string externalPaymentId)
        {
            var payment = await _repo.GetByPayPalOrderIdAsync(externalPaymentId)
                ?? throw new BusinessException("PAYMENT_NOT_FOUND");

            var captureResult = await _payPalService
                .CaptureOrderAsync(payment.ExternalPaymentId);

            if (captureResult.Status == "COMPLETED")
            {
                payment.MarkCompleted();

                await _publisher.PublishAsync(
                    exchange: "payment.exchange",
                    routingKey: "payment.completed",
                    message: new PaymentCompletedEvent
                    {
                        PaymentId = payment.Id.ToString(),
                        Amount = payment.Amount,
                        Currency = payment.Currency,
                        CompletedAt = payment.CompletedAt!.Value

                    });

                return PaymentMapper.ToCaptureResultDto(payment);
            }

            payment.MarkFailed(captureResult.FailureReason);
            await _repo.SaveAsync();

            return PaymentMapper.ToCaptureResultDto(payment);
        }

    }
}
