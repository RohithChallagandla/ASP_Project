using Microsoft.EntityFrameworkCore;
using RohithsFoodHub.Models;

namespace RohithsFoodHub.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<AppUser> Users { get; set; }
    public DbSet<FoodCategory> FoodCategories { get; set; }
    public DbSet<FoodItem> FoodItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<AppUser>().HasIndex(u => u.Email).IsUnique();

        // A category cannot be deleted while it still has food items.
        b.Entity<FoodItem>()
            .HasOne(f => f.Category).WithMany(c => c.FoodItems)
            .HasForeignKey(f => f.CategoryId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<Order>()
            .HasOne(o => o.User).WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);

        // Deleting an order removes its lines and payments.
        b.Entity<OrderDetail>()
            .HasOne(d => d.Order).WithMany(o => o.OrderDetails)
            .HasForeignKey(d => d.OrderId).OnDelete(DeleteBehavior.Cascade);

        // A food item that has been ordered cannot be hard-deleted (keeps order history intact).
        b.Entity<OrderDetail>()
            .HasOne(d => d.FoodItem).WithMany(f => f.OrderDetails)
            .HasForeignKey(d => d.FoodItemId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<Payment>()
            .HasOne(p => p.Order).WithMany(o => o.Payments)
            .HasForeignKey(p => p.OrderId).OnDelete(DeleteBehavior.Cascade);
    }
}
