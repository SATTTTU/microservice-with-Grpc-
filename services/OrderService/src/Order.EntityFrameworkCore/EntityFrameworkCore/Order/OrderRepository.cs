using Microsoft.EntityFrameworkCore;
using Order.Domain.Entities;
using Order.Domain.Interfaces;
using System;
using System.Threading.Tasks;

namespace Order.EntityFrameworkCore
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _db;
        public OrderRepository(OrderDbContext db) => _db = db;

        public async Task<Orders> CreateAsync(Orders order)
        {
            var ent = (await _db.Orders.AddAsync(order)).Entity;
            await _db.SaveChangesAsync();
            return ent;
        }

        public async Task<Orders?> GetByIdAsync(int id)
        {
            return await _db.Orders.FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task UpdateAsync(Orders order)
        {
            var existing = await _db.Orders
                .FirstOrDefaultAsync(o => o.Id == order.Id);

            if (existing == null)
                throw new InvalidOperationException("Order not found");

            _db.Entry(existing).CurrentValues.SetValues(order);
            await _db.SaveChangesAsync();
        }
    
}
}
