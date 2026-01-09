using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;
using Payment.Domain.Interfaces;
using Payment.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Payment.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly PaymentDbContext _context;

        public PaymentRepository(PaymentDbContext context)
        {
            _context = context;
        }

        public async Task InsertAsync(Payments payment)
        {
            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();
        }

        public async Task<Payments?> GetByPayPalOrderIdAsync(string payPalOrderId)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(x => x.ExternalPaymentId == payPalOrderId);
        }

        // IMPORTANT: no Update(), no reload, no SetValues
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}
