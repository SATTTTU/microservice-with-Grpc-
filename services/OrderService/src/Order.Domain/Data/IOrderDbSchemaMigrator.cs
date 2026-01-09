using System.Threading.Tasks;

namespace Order.Data;

public interface IOrderDbSchemaMigrator
{
    Task MigrateAsync();
}
