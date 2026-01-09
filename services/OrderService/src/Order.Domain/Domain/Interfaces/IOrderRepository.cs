using System.Threading.Tasks;
using Order.Domain.Entities;

namespace Order.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<Orders> CreateAsync(Orders order);
        Task<Orders?> GetByIdAsync(int id);
        Task UpdateAsync(Orders order);
    }
}
