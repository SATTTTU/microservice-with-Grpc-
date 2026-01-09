using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Order.DTOs;
using OrderProto;
using OrderServiceApp.Services;
using PaymentProto;
using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;

namespace Order.Controllers;

[Route("api/orders")]
public class OrderController : AbpController
{
    private readonly IOrderAppService _orderAppService;
    private readonly ILogger<OrderController> _logger;

    public OrderController(
        IOrderAppService orderAppService,
        ILogger<OrderController> logger)
    {
        _orderAppService = orderAppService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderRequest request)
    {
        _logger.LogInformation(
            "CreateOrder request received. Payload: {@Request}",
            request);

        try
        {
            var result = await _orderAppService.CreateOrderAsync(request);

            _logger.LogInformation(
                "CreateOrder completed successfully. OrderId: {OrderId}",
                result?.OrderId);

            return Ok(result);
        }
        catch (BusinessException ex)
        {
            _logger.LogWarning(
                ex,
                "Business exception while creating order.");

            return BadRequest(new
            {
                error = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unexpected error while creating order.");

            return StatusCode(500, new
            {
                error = "An unexpected error occurred while creating the order."
            });
        }
    }

    [HttpPost("capture-payment")]
    public async Task<IActionResult> CapturePayment([FromBody] CapturePaymentDto request)
    {
        _logger.LogInformation(
            "CapturePayment request received. ExternalPaymentId: {ExternalPaymentId}",
            request.ExternalPaymentId);

        try
        {
            var result = await _orderAppService.CapturePaymentAsync(
                request.Token);

            _logger.LogInformation(
                "Payment captured successfully. ExternalPaymentId: {ExternalPaymentId}",
                request.ExternalPaymentId);

            return Ok(result);
        }
        catch (BusinessException ex)
        {
            _logger.LogWarning(
                ex,
                "Business exception while capturing payment.");

            return BadRequest(new
            {
                error = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unexpected error while capturing payment.");

            return StatusCode(500, new
            {
                error = "An unexpected error occurred while capturing payment."
            });
        }
    }
}
