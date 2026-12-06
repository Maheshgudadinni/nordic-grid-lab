using Microsoft.EntityFrameworkCore;
using NordicGrid.Api.Models;

namespace NordicGrid.Api.Data;

public class NordicGridDbContext(DbContextOptions<NordicGridDbContext> options) : DbContext(options)
{
    public DbSet<MeteringPoint> MeteringPoints => Set<MeteringPoint>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MeteringPoint>(entity =>
        {
            entity.ToTable("MeteringPoints");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.GsrnNumber)
                .IsRequired()
                .HasMaxLength(32);

            entity.HasIndex(e => e.GsrnNumber)
                .IsUnique();

            entity.Property(e => e.CustomerName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Address)
                .IsRequired()
                .HasMaxLength(300);

            entity.Property(e => e.GridArea)
                .IsRequired()
                .HasMaxLength(16);

            entity.HasIndex(e => e.GridArea);

            entity.Property(e => e.CommodityType)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(e => e.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(e => e.MonthlyUsage)
                .HasPrecision(18, 2);

            entity.Property(e => e.Unit)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(10);
        });
    }
}
