using Microsoft.EntityFrameworkCore;
using DotNet10.SampleApp.Web.Models;

namespace DotNet10.SampleApp.Web.Data;

public sealed class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options)
        : base(options)
    {
    }

    public DbSet<CatalogItemRecord> CatalogItems => Set<CatalogItemRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CatalogItemRecord>(entity =>
        {
            entity.ToTable("CatalogItems");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(80).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(280).IsRequired();
            entity.Property(item => item.Category).HasMaxLength(40).IsRequired();
            entity.Property(item => item.Price).HasColumnType("TEXT");
        });
    }
}
