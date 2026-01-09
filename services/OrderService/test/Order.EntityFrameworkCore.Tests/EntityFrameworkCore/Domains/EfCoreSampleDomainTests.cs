using Order.Samples;
using Xunit;

namespace Order.EntityFrameworkCore.Domains;

[Collection(OrderTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<OrderEntityFrameworkCoreTestModule>
{

}
