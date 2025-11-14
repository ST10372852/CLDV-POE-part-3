using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using CLDV6212POE.PART1.WebApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace FunctionApp
{
    public class OrderCreatedMessage
    {
        public string messageType { get; set; }
        public int orderId { get; set; }
        public int customerId { get; set; }
        public DateTime createdAt { get; set; }
    }

    public class Function
    {
        private readonly IServiceProvider _serviceProvider;

        public Function(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        [Function("ProcessOrder")]
        public async Task Run([ServiceBusTrigger("orders-queue", Connection = "ServiceBusConnection")] string myQueueItem, FunctionContext context)
        {
            var log = context.GetLogger<Function>();
            log.LogInformation($"ServiceBus queue trigger function processed message: {myQueueItem}");

            var msg = JsonSerializer.Deserialize<OrderCreatedMessage>(myQueueItem);
            if (msg == null)
            {
                log.LogError("Invalid message format.");
                return;
            }

            // Resolve a scope with RetailContext
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<RetailContext>();

            var order = await db.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.OrderId == msg.orderId);
            if (order == null)
            {
                log.LogError($"Order {msg.orderId} not found in DB.");
                return;
            }

            // Example processing: decrement inventory and mark confirmed
            try
            {
                bool stockOk = true;
                foreach (var item in order.OrderItems)
                {
                    var product = await db.Products.FirstOrDefaultAsync(p => p.ProductId == item.ProductId);
                    if (product == null)
                    {
                        stockOk = false;
                        break;
                    }
                    if (product.StockQty < item.Quantity)
                    {
                        stockOk = false;
                        break;
                    }
                    product.StockQty -= item.Quantity;
                    db.Products.Update(product);
                }

                if (!stockOk)
                {
                    order.Status = "Failed";
                }
                else
                {
                    order.Status = "Confirmed";
                }

                db.Orders.Update(order);
                await db.SaveChangesAsync();

                log.LogInformation($"Processed order {order.OrderId} status={order.Status}");
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Processing failed");
                throw; // will cause retry / DLQ
            }
        }
    }
}

