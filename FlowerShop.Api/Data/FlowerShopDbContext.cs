using FlowerShop.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Api.Data;

public class FlowerShopDbContext : IdentityDbContext<IdentityUser>
{
    public FlowerShopDbContext(DbContextOptions<FlowerShopDbContext> options)
        : base(options)
    {
    }

    public DbSet<Flower> Flowers => Set<Flower>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var flower = modelBuilder.Entity<Flower>();

        flower.Property(f => f.Name).IsRequired().HasMaxLength(100);
        flower.Property(f => f.Type).IsRequired().HasMaxLength(50);
        flower.Property(f => f.Price).HasPrecision(10, 2);
        flower.Property(f => f.Description).HasMaxLength(1000);
    }
}