using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderManagerServices;
using OrderData;
using orderSystemAPI.Models;

namespace orderSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly OrderManagerService _appservice;

        public OrdersController()
        {
            _appservice = new OrderManagerService();
        }
        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetAllOrders()
        {
            var orders = _appservice.GetOrders();
            return Ok(orders);
        }
        [HttpGet("{id}")]
        public ActionResult<Order> GetOrderById(int id)
        {
            var order = _appservice.GetOrder(id);

            if (order == null)
            {
                return NotFound();
            }

            return Ok(order);
        }
        [HttpPost]
        public IActionResult CreateOrder([FromBody] OrderViewModel order)
        {
            if (order == null)
            {
                return BadRequest("Order data is required.");
            }

            var newOrder = new Order
            {
                CustomerName = order.CustomerName,
                ProductName = order.ProductName,
                Quantity = order.Quantity,
                Status = "Pending"
            };

            _appservice.CreateOrder(
                newOrder.CustomerName,
                newOrder.ProductName,
                newOrder.Quantity
            );

            return Ok(newOrder);
        }

        [HttpPatch("{id}")]
        public IActionResult UpdateOrder(int id, [FromBody] OrderViewModel order)
        {
            if (order == null)
            {
                return BadRequest("Order data is required.");
            }

            var existingOrder = _appservice.GetOrder(id);

            if (existingOrder == null)
            {
                return NotFound();
            }

            _appservice.UpdateOrder(
                id,
                order.ProductName,
                order.Quantity
            );

            return NoContent();
        }

        [HttpPatch("{id}/status")]
        public IActionResult UpdateOrderStatus(int id, [FromBody] StatusViewModel model)
        {
            if (model == null)
            {
                return BadRequest("Status is required.");
            }

            var existingOrder = _appservice.GetOrder(id);

            if (existingOrder == null)
            {
                return NotFound();
            }

            _appservice.UpdateOrderStatus(id, model.Status);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var existingOrder = _appservice.GetOrder(id);

            if (existingOrder == null)
            {
                return NotFound();
            }

            _appservice.DeleteOrder(id);

            return NoContent();
        }

    }
}

           