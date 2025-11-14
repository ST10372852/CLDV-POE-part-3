using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CLDV6212POE.PART1.WebApp.Data;
using CLDV6212POE.PART1.WebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CLDV6212POE.PART1.WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly RetailContext _db;
        public CustomersController(RetailContext db) { _db = db; }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var c = await _db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.CustomerId == id);
            if (c == null) return NotFound(new { success = false });
            return Ok(new { success = true, data = c });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer customer)
        {
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = customer.CustomerId }, new { success = true, data = customer });
        }
    }
}
