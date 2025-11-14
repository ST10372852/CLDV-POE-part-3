using System;

namespace CLDV6212POE.PART1.WebApp.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        // Navigation
        public Order Order { get; set; }
        public Product Product { get; set; }
    }
}

