using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Order;
using Order.Domain.Entities;
using Order.Domain.Interfaces;
using Order.DTOs;
using OrderProto;
using PaymentProto;
using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace OrderServiceApp.Services
{
    public class OrderAppService : ApplicationService,IOrderAppService
    {
        private readonly IOrderRepository _repo;
        private readonly shared.Messaging.RabbitMqPublisher _publisher;
        private readonly ILogger<OrderAppService> _logger;
        private readonly IDistributedCache _cache;
        private readonly PaymentProto.PaymentService.PaymentServiceClient _paymentClient;

        public OrderAppService(
            IOrderRepository repo,
            shared.Messaging.RabbitMqPublisher publisher,
            ILogger<OrderAppService> logger,
            IDistributedCache cache,
            PaymentProto.PaymentService.PaymentServiceClient paymentClient)
        {
            _repo = repo;
            _publisher = publisher;
            _logger = logger;
            _cache = cache;
            _paymentClient = paymentClient;
        }

        public async Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request)
        {
            var idempotencyKey =
                $"idempotency_order_{request.UserId}_{request.Amount}_{request.Currency}";

            //if (!string.IsNullOrEmpty(await _cache.GetStringAsync(idempotencyKey)))
            //{
            //    throw new InvalidOperationException("Duplicate request detected");
            //}

            await _cache.SetStringAsync(
                idempotencyKey,
                "processing",
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10)
                });

            // 1. Create order (NOT persisted)
            var order = OrderApplicationMappers.Map(request);

            // 2. Call Payment service
            var paymentResponse = await _paymentClient.CreatePaymentAsync(
                new CreatePaymentRequest
                {
                    AmountMinor = request.Amount,
                    Currency = order.Currency.ToString().ToUpperInvariant(),
                    ReturnUrl = "http://localhost:5173/checkout/success",
                    CancelUrl = "http://localhost:5173/checkout/cancel",
                    IdempotencyKey = order.Id.ToString()
                });

            // 3. Set PaymentId BEFORE persistence
            order.SetPaymentId(paymentResponse.PaymentId);
            order.SetApprovalUrl(paymentResponse.ApprovalUrl);


            // 4. Persist ONCE
            await _repo.CreateAsync(order);

            // 5. Publish event
            var orderEvent = OrderApplicationMappers.MapToEvent(order);
            await _publisher.PublishAsync(
                "order_exchange",
                "order.created",
                orderEvent);

            return new CreateOrderResponse
            {
                OrderId = order.Id,
                Amount = order.Amount,
                Currency = (OrderProto.Currency)(Order.Domain.Entities.Currency)order.Currency,
                Status = (OrderProto.OrderStatus)order.Status,
                PaymentId = order.PaymentId,
                ApprovalUrl=order.ApprovedUrl
               
            };
        }


        public async Task<GetOrderResponse> GetOrderAsync(GetOrderRequest request)
        {
            var cacheKey = $"order_{request.OrderId}";
            var cached = await _cache.GetStringAsync(cacheKey);

            if (!string.IsNullOrEmpty(cached))
            {
                var order = JsonConvert.DeserializeObject<Orders>(cached);
                return OrderApplicationMappers.MapToGetResponse(order!);
            }

            var entity = await _repo.GetByIdAsync(request.OrderId);
            if (entity == null)
                throw new InvalidOperationException("Order not found");

            await _cache.SetStringAsync(
                cacheKey,
                JsonConvert.SerializeObject(entity),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
                });

            return OrderApplicationMappers.MapToGetResponse(entity);
        }

        public async Task<UpdateOrderStatusResponse> UpdateOrderStatusAsync(
            UpdateOrderStatusRequest request)
        {
            var order = await _repo.GetByIdAsync(request.OrderId);
            if (order == null)
                return new UpdateOrderStatusResponse { Ok = false };

            order.Status = (Order.Domain.Entities.OrderStatus)request.Status;

            await _repo.UpdateAsync(order);
            await _cache.RemoveAsync($"order_{request.OrderId}");

            return new UpdateOrderStatusResponse { Ok = true };
        }
        public async Task<CapturePaymentResultDto> CapturePaymentAsync(
     string token)
        {
            var grpcResponse = await _paymentClient.CapturePaymentAsync(
                new CapturePaymentRequest
                {
                    Token = token
                });

            return new CapturePaymentResultDto
            {
                PaymentId = grpcResponse.PaymentId,
                Status = grpcResponse.Status.ToString(),
                FailureReason = grpcResponse.FailureReason
            };
        }



    }
}
