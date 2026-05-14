using Microsoft.EntityFrameworkCore;
using OmicronECommerce.Domain.Entities;

namespace OmicronECommerce.Infrastructure.Persistence;

public class OmicronECommerceDbContext : DbContext
{
    public OmicronECommerceDbContext(DbContextOptions<OmicronECommerceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OmicronECommerceDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}