using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new[]
            {
            new { Id = 1, Name = "Laptop", Price = 15000000 },
            new { Id = 2, Name = "Mouse", Price = 200000 },
            new { Id = 3, Name = "Keyboard", Price = 500000 }
        };

            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = new { Id = id, Name = $"Product {id}", Price = 1000000 };
            return Ok(product);
        }
    }
}
