using Microsoft.EntityFrameworkCore;
using VisualProductSearch.Domain.Entities;
using VisualProductSearch.Infrastructure.Persistence.Configurations;

namespace VisualProductSearch.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Model> Models => Set<Model>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ModelConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}
