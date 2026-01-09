using Volo.Abp.Modularity;

namespace Order;

public abstract class OrderApplicationTestBase<TStartupModule> : OrderTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
