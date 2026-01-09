using Order.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Order.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(OrderEntityFrameworkCoreModule),
    typeof(OrderApplicationContractsModule)
    )]
public class OrderDbMigratorModule : AbpModule
{
}
