using Microsoft.EntityFrameworkCore;
using WebApplication5.Entities;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .HasOne(x => x.Category) 
            .WithMany(x => x.Products) 
            .HasForeignKey(x => x.CategoryId); 

        modelBuilder.Entity<Order>()
            .HasMany(x => x.Products)
            .WithMany();
    }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Order> Orders { get; set; }
}
