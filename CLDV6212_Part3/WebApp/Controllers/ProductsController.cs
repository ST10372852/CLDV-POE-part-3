using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CLDV6212POE.PART1.WebApp.Services;
using CLDV6212POE.PART1.WebApp.Models;
using Microsoft.AspNetCore.Http;

namespace CLDV6212POE.PART1.WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _products;
        private readonly IBlobService _blobService;
        public ProductsController(IProductService products, IBlobService blobService) 
        { 
            _products = products;
            _blobService = blobService;
        }

        [HttpGet]
        public async Task<IActionResult> Get(int page = 1, int pageSize = 20)
        {
            var list = await _products.GetProductsAsync(page, pageSize);
            return Ok(new { success = true, data = list });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _products.GetProductAsync(id);
            if (item == null) return NotFound(new { success = false, error = "Product not found" });
            return Ok(new { success = true, data = item });
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] Product product, IFormFile? imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                using var stream = imageFile.OpenReadStream();
                var fileName = $"{Guid.NewGuid()}_{imageFile.FileName}";
                var imageUrl = await _blobService.UploadBlobAsync(fileName, stream);
                product.ImageUrl = imageUrl;
            }

            var created = await _products.CreateProductAsync(product);
            return CreatedAtAction(nameof(GetById), new { id = created.ProductId }, new { success = true, data = created });
        }

        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { success = false, error = "No file uploaded" });

            using var stream = file.OpenReadStream();
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var url = await _blobService.UploadBlobAsync(fileName, stream);
            return Ok(new { success = true, url });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Product product)
        {
            if (id != product.ProductId) return BadRequest(new { success = false, error = "Id mismatch" });
            var updated = await _products.UpdateProductAsync(product);
            return Ok(new { success = true, data = updated });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _products.DeleteProductAsync(id);
            return Ok(new { success = true });
        }
    }
}
