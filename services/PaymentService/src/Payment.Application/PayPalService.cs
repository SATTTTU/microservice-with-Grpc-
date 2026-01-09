using Microsoft.Extensions.Options;
using Payment.Application.Config;
using PayPalCheckoutSdk.Core;
using PayPalCheckoutSdk.Orders;
using Shared.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class PayPalService : IPayPalService
{
    private readonly PayPalHttpClient _client;

    public PayPalService(IOptions<PayPalOptions> options)
    {
        var opt = options.Value;

        PayPalEnvironment environment =
            opt.Mode == "Live"
                ? new LiveEnvironment(opt.ClientId, opt.ClientSecret)
                : new SandboxEnvironment(opt.ClientId, opt.ClientSecret);

        _client = new PayPalHttpClient(environment);
    }

    public async Task<PayPalCreateOrderResult> CreateOrderAsync(
        decimal amount,
        string currency,
        string returnUrl,
        string cancelUrl)
    {
        var orderRequest = new OrderRequest
        {
            CheckoutPaymentIntent = "CAPTURE",
            ApplicationContext = new ApplicationContext
            {
                ReturnUrl = returnUrl,
                CancelUrl = cancelUrl
            },
            PurchaseUnits = new List<PurchaseUnitRequest>
            {
                new PurchaseUnitRequest
                {
                    AmountWithBreakdown = new AmountWithBreakdown
{
    CurrencyCode = currency.ToUpperInvariant(),
    Value = amount.ToString("F2")
}

                }
            }
        };

        var request = new OrdersCreateRequest();
        request.Prefer("return=representation");
        request.RequestBody(orderRequest);

        var response = await _client.Execute(request);
        var order = response.Result<Order>();

        var approvalUrl = order.Links
            .First(x => x.Rel == "approve")
            .Href;

        return new PayPalCreateOrderResult
        {
            ExternalPaymentId = order.Id,
            ApprovalUrl = approvalUrl
        };
    }

    public async Task<PayPalCaptureResult> CaptureOrderAsync(
        string externalPaymentId)
    {
        var request = new OrdersCaptureRequest(externalPaymentId);
        request.RequestBody(new OrderActionRequest());

        var response = await _client.Execute(request);
        var order = response.Result<Order>();

        return new PayPalCaptureResult
        {
            Status = order.Status,
            FailureReason = order.Status != "COMPLETED"
                ? order.Status
                : null
        };
    }
}
