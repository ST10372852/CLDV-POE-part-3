using System.Collections.Generic;
using System.Threading.Tasks;
using CLDV6212POE.PART1.WebApp.Models;

namespace CLDV6212POE.PART1.WebApp.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetProductsAsync(int page = 1, int pageSize = 20);
        Task<Product> GetProductAsync(int id);
        Task<Product> CreateProductAsync(Product product);
        Task<Product> UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
    }
}

