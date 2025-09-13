using System.Collections.Generic;
using System.Threading.Tasks;

namespace Order.ApplicationCore.Interfaces
{
    public interface IOrderService
    {
        Task<System.Collections.Generic.IEnumerable<Order.ApplicationCore.Entities.Order>> GetAllAsync();
        Task<Order.ApplicationCore.Entities.Order?> GetByIdAsync(int id);
        Task<System.Collections.Generic.IEnumerable<Order.ApplicationCore.Entities.Order>> GetByCustomerIdAsync(int customerId);
        Task<Order.ApplicationCore.Entities.Order> CreateAsync(Order.ApplicationCore.Entities.Order order);
        Task UpdateAsync(Order.ApplicationCore.Entities.Order order);
        Task DeleteAsync(int id);
    }
}
