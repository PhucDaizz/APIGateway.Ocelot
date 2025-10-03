using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetOrders()
        {
            var orders = new[]
            {
            new { Id = 1, ProductId = 1, Quantity = 2, Total = 30000000 },
            new { Id = 2, ProductId = 2, Quantity = 5, Total = 1000000 }
        };

            return Ok(orders);
        }
    }
}
