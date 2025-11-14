using System.Threading.Tasks;

namespace CLDV6212POE.PART1.WebApp.Services.Infrastructure
{
    public interface IServiceBusPublisher
    {
        Task PublishAsync(string queueOrTopicName, string messageJson);
    }
}

