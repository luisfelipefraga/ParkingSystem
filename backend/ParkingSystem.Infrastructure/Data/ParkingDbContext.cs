using Microsoft.EntityFrameworkCore;
using ParkingSystem.Core.Entities;

namespace ParkingSystem.Infrastructure.Data;

public class ParkingDbContext : DbContext
{
    public ParkingDbContext(
        DbContextOptions<ParkingDbContext> options)
        : base(options)
    {
    }

    public DbSet<ParkingStay> ParkingStays { get; set; }

    public DbSet<PriceTable> PriceTables { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ParkingStay>()
            .Property(p => p.LicensePlate)
            .IsRequired()
            .HasMaxLength(10);

        modelBuilder.Entity<ParkingStay>()
            .HasIndex(p => p.LicensePlate);

        modelBuilder.Entity<ParkingStay>()
            .HasIndex(p => p.LicensePlate)
            .IsUnique()
            .HasFilter("ExitTime IS NULL");

        modelBuilder.Entity<ParkingStay>()
            .HasOne(p => p.PriceTable)
            .WithMany()
            .HasForeignKey(p => p.PriceTableId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}