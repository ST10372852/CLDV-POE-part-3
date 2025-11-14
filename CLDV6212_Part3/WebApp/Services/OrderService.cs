using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CLDV6212POE.PART1.WebApp.Data;
using CLDV6212POE.PART1.WebApp.Dtos;
using CLDV6212POE.PART1.WebApp.Models;
using CLDV6212POE.PART1.WebApp.Services.Infrastructure;

namespace CLDV6212POE.PART1.WebApp.Services
{
    public class OrderService : IOrderService
    {
        private readonly RetailContext _db;
        private readonly IServiceBusPublisher _publisher;
        public OrderService(RetailContext db, IServiceBusPublisher publisher)
        {
            _db = db;
            _publisher = publisher;
        }

        // Creates an order, commits DB transaction, then publishes a message to Service Bus
        public async Task<int> CreateOrderAsync(CreateOrderDto dto)
        {
            if (dto == null || dto.Items == null || !dto.Items.Any())
                throw new ArgumentException("Order must have at least one item.");

            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var order = new Order
                {
                    CustomerId = dto.CustomerId,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow
                };

                _db.Orders.Add(order);
                await _db.SaveChangesAsync();

                decimal total = 0;
                foreach (var it in dto.Items)
                {
                    var product = await _db.Products.FirstOrDefaultAsync(p => p.ProductId == it.ProductId);
                    if (product == null) throw new Exception($"Product {it.ProductId} not found.");

                    var orderItem = new OrderItem
                    {
                        OrderId = order.OrderId,
                        ProductId = product.ProductId,
                        Quantity = it.Quantity,
                        UnitPrice = product.Price
                    };

                    _db.OrderItems.Add(orderItem);
                    total += product.Price * it.Quantity;
                }

                order.TotalAmount = total;
                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                // publish message AFTER commit
                var message = new
                {
                    messageType = "OrderCreated",
                    orderId = order.OrderId,
                    customerId = order.CustomerId,
                    createdAt = order.CreatedAt,
                };
                await _publisher.PublishAsync("orders-queue", System.Text.Json.JsonSerializer.Serialize(message));

                return order.OrderId;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
    }
}

