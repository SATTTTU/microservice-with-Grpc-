using Order.Samples;
using Xunit;

namespace Order.EntityFrameworkCore.Applications;

[Collection(OrderTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<OrderEntityFrameworkCoreTestModule>
{

}
