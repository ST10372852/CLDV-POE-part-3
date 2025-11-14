using Microsoft.EntityFrameworkCore;
using CLDV6212POE.PART1.WebApp.Models;

namespace CLDV6212POE.PART1.WebApp.Data
{
    public class RetailContext : DbContext
    {
        public RetailContext(DbContextOptions<RetailContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // configure relationships & constraints if needed
            builder.Entity<Order>()
                   .HasMany(o => o.OrderItems)
                   .WithOne(oi => oi.Order)
                   .HasForeignKey(oi => oi.OrderId);
            builder.Entity<OrderItem>()
                   .HasOne(oi => oi.Product)
                   .WithMany()
                   .HasForeignKey(oi => oi.ProductId);
            builder.Entity<Order>()
                   .HasOne(o => o.Customer)
                   .WithMany()
                   .HasForeignKey(o => o.CustomerId);
        }
    }
}

