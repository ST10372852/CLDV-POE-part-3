using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CLDV6212POE.PART1.WebApp.Dtos;
using CLDV6212POE.PART1.WebApp.Services;

namespace CLDV6212POE.PART1.WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orders;
        public OrdersController(IOrderService orders) { _orders = orders; }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
        {
            var orderId = await _orders.CreateOrderAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = orderId }, new { success = true, orderId });
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            // placeholder: implement GET order details endpoint if desired
            return Ok(new { success = true, data = new { orderId = id } });
        }
    }
}
