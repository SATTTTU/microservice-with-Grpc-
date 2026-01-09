using Order.Domain.Entities;
using OrderProto;
using Riok.Mapperly.Abstractions;
using shared.Events;

namespace Order;

[Mapper]
public  partial class OrderApplicationMappers
{
    public static partial Orders Map(CreateOrderRequest request);

    public static partial CreateOrderResponse Map(Orders order);

    public static partial GetOrderResponse MapToGetResponse(Orders order);

    public static partial OrderCreatedEvent MapToEvent(Orders order);
}
