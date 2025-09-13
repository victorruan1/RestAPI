using Order.ApplicationCore.Entities;
using Order.ApplicationCore.Interfaces;
using Order.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Order.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repo;

        public OrderService(IOrderRepository repo)
        {
            _repo = repo;
        }

        public Task<Order.ApplicationCore.Entities.Order> CreateAsync(Order.ApplicationCore.Entities.Order order)
        {
            return _repo.AddAsync(order);
        }

        public Task DeleteAsync(int id)
        {
            return _repo.DeleteAsync(id);
        }

        public Task<System.Collections.Generic.IEnumerable<Order.ApplicationCore.Entities.Order>> GetAllAsync()
        {
            return _repo.GetAllAsync();
        }

        public Task<Order.ApplicationCore.Entities.Order?> GetByIdAsync(int id)
        {
            return _repo.GetByIdAsync(id);
        }

        public Task<System.Collections.Generic.IEnumerable<Order.ApplicationCore.Entities.Order>> GetByCustomerIdAsync(int customerId)
        {
            return _repo.GetByCustomerIdAsync(customerId);
        }

        public Task UpdateAsync(Order.ApplicationCore.Entities.Order order)
        {
            return _repo.UpdateAsync(order);
        }
    }
}
