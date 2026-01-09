using System;
using System.Threading.Tasks;
using Payment.Domain.Entities;

namespace Payment.Domain.Interfaces
{
    public interface IPaymentRepository
    {
        Task InsertAsync(Payments payment);
        Task<Payments?> GetByPayPalOrderIdAsync(string payPalOrderId);
        Task SaveAsync();
    }
}
