using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CLDV6212POE.PART1.WebApp.Data;
using CLDV6212POE.PART1.WebApp.Models;

namespace CLDV6212POE.PART1.WebApp.Services
{
    public class ProductService : IProductService
    {
        private readonly RetailContext _db;
        public ProductService(RetailContext db) { _db = db; }

        public async Task<Product> CreateProductAsync(Product product)
        {
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            return product;
        }

        public async Task DeleteProductAsync(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p != null)
            {
                _db.Products.Remove(p);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<Product> GetProductAsync(int id)
        {
            return await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<IEnumerable<Product>> GetProductsAsync(int page = 1, int pageSize = 20)
        {
            return await _db.Products.AsNoTracking()
                        .OrderBy(p => p.ProductId)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync();
        }

        public async Task<Product> UpdateProductAsync(Product product)
        {
            _db.Products.Update(product);
            await _db.SaveChangesAsync();
            return product;
        }
    }
}

