using System;
using System.Collections.Generic;

namespace CLDV6212POE.PART1.WebApp.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Failed, Cancelled
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Navigation
        public Customer Customer { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new();
    }
}

