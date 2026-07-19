using GlazySkinBackend.Stroage.Entities.Configurations;
using GlazySkinBackend.Stroage.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.DbContexts;

public class GlazySkinDbContext:DbContext
{
    public GlazySkinDbContext(DbContextOptions<GlazySkinDbContext> options):base(options){ }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<User> Users { get; set; }
    
    public DbSet<CartProduct> CartProducts { get; set; }
    
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Order> Orders { get; set; }
    
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration()); 
        modelBuilder.ApplyConfiguration(new UserConfiguration()); 
        modelBuilder.ApplyConfiguration(new CartConfiguration()); 
        modelBuilder.ApplyConfiguration(new OrderConfiguration());
        modelBuilder.ApplyConfiguration(new CartProductConfiguration());
        modelBuilder.ApplyConfiguration(new SessionConfiguration());
        modelBuilder.ApplyConfiguration(new OrderItemConfiguration()); 
        base.OnModelCreating(modelBuilder);
    }
}