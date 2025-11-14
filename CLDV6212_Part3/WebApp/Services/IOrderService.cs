using System.Threading.Tasks;
using CLDV6212POE.PART1.WebApp.Dtos;

namespace CLDV6212POE.PART1.WebApp.Services
{
    public interface IOrderService
    {
        Task<int> CreateOrderAsync(CreateOrderDto dto);
    }
}

