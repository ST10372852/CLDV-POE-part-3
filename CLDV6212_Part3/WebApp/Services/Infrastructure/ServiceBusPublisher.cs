using System.Text;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;

namespace CLDV6212POE.PART1.WebApp.Services.Infrastructure
{
    public class ServiceBusPublisher : IServiceBusPublisher
    {
        private readonly ServiceBusClient _client;
        private readonly string _connectionString;

        public ServiceBusPublisher(IConfiguration config)
        {
            _connectionString = config["ServiceBus:ConnectionString"];
            _client = new ServiceBusClient(_connectionString);
        }

        public async Task PublishAsync(string queueOrTopicName, string messageJson)
        {
            ServiceBusSender sender = _client.CreateSender(queueOrTopicName);
            using ServiceBusMessageBatch messageBatch = await sender.CreateMessageBatchAsync();

            var msg = new ServiceBusMessage(Encoding.UTF8.GetBytes(messageJson))
            {
                ContentType = "application/json"
            };

            if (!messageBatch.TryAddMessage(msg))
            {
                // If the message is too large for a single batch - send directly
                await sender.SendMessageAsync(msg);
                return;
            }

            await sender.SendMessagesAsync(messageBatch);
        }
    }
}

