using Microsoft.EntityFrameworkCore;
using Order.ApplicationCore.Entities;
using Order.ApplicationCore.Interfaces;
using Order.Infrastructure.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Order.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _db;

        public OrderRepository(OrderDbContext db)
        {
            _db = db;
        }

        public async Task<Order.ApplicationCore.Entities.Order> AddAsync(Order.ApplicationCore.Entities.Order order)
        {
            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            return order;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.Orders.FindAsync(id);
            if (entity != null)
            {
                _db.Orders.Remove(entity);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Order.ApplicationCore.Entities.Order>> GetAllAsync()
        {
            return await _db.Orders.Include(o => o.OrderDetails).ToListAsync();
        }

        public async Task<Order.ApplicationCore.Entities.Order?> GetByIdAsync(int id)
        {
            return await _db.Orders.Include(o => o.OrderDetails).FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Order.ApplicationCore.Entities.Order>> GetByCustomerIdAsync(int customerId)
        {
            return await _db.Orders.Include(o => o.OrderDetails).AsNoTracking().Where(o => o.CustomerId == customerId).ToListAsync();
        }

        public async Task UpdateAsync(Order.ApplicationCore.Entities.Order order)
        {
            _db.Orders.Update(order);
            await _db.SaveChangesAsync();
        }
    }
}
