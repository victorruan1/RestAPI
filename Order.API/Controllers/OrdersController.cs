using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Order.ApplicationCore.Entities;
using Order.ApplicationCore.Interfaces;

namespace Order.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service)
        {
            _service = service;
        }

        // a. Get all Orders
        [HttpGet]
        public async Task<IEnumerable<Order.ApplicationCore.Entities.Order>> GetAll()
        {
            return await _service.GetAllAsync();
        }

        // b. Save the new Order
        [HttpPost]
        public async Task<ActionResult<Order.ApplicationCore.Entities.Order>> Create(
            Order.ApplicationCore.Entities.Order order
        )
        {
            var created = await _service.CreateAsync(order);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // c. Get Order By Customer Id
        [HttpGet("by-customer/{customerId}")]
        public async Task<IEnumerable<Order.ApplicationCore.Entities.Order>> GetByCustomer(
            int customerId
        )
        {
            return await _service.GetByCustomerIdAsync(customerId);
        }

        // Helper: get by id
        [HttpGet("{id}")]
        public async Task<ActionResult<Order.ApplicationCore.Entities.Order>> GetById(int id)
        {
            var o = await _service.GetByIdAsync(id);
            if (o == null)
                return NotFound();
            return o;
        }

        // d. Delete the Order
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        // e. Update the Order
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Order.ApplicationCore.Entities.Order order)
        {
            if (id != order.Id)
                return BadRequest();
            await _service.UpdateAsync(order);
            return NoContent();
        }
    }
}
