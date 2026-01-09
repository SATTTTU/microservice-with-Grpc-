using Xunit;

namespace Order.EntityFrameworkCore;

[CollectionDefinition(OrderTestConsts.CollectionDefinitionName)]
public class OrderEntityFrameworkCoreCollection : ICollectionFixture<OrderEntityFrameworkCoreFixture>
{

}
