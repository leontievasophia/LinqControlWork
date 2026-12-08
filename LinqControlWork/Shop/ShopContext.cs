using Microsoft.EntityFrameworkCore;

namespace LinqControlWork.Shop
{
    public class ShopContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(
                Environment.GetEnvironmentVariable("SHOP_DB_CONNECTION")
                ?? throw new InvalidOperationException(
                    "Connection string is missing"));
        }
    }
}