using Microsoft.EntityFrameworkCore;
using Order.ApplicationCore.Entities;

namespace Order.Infrastructure.Data
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
        {
        }

    public DbSet<Order.ApplicationCore.Entities.Order> Orders { get; set; } = null!;
    public DbSet<Order.ApplicationCore.Entities.OrderDetail> OrderDetails { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order.ApplicationCore.Entities.Order>(eb =>
            {
                eb.HasKey(e => e.Id);
                eb.Property(e => e.CustomerName).HasMaxLength(200);
                eb.Property(e => e.ShippingAddress).HasMaxLength(500);
                eb.Property(e => e.PaymentName).HasMaxLength(100);
                eb.HasMany(e => e.OrderDetails).WithOne(d => d.Order).HasForeignKey(d => d.Order_Id).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Order.ApplicationCore.Entities.OrderDetail>(eb =>
            {
                eb.HasKey(e => e.Id);
                eb.Property(e => e.Product_Name).HasMaxLength(200);
            });
        }
    }
}
