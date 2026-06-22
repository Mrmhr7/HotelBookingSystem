using HotelBooking.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<Room> Rooms => Set<Room>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Hotel>(entity =>
        {
            entity.ToTable("Hotels");
            entity.HasKey(h => h.HotelId);
            entity.Property(h => h.HotelId).ValueGeneratedOnAdd();
            entity.Property(h => h.HotelName).IsRequired().HasMaxLength(200);
            entity.Property(h => h.Address).IsRequired().HasMaxLength(500);
            entity.Property(h => h.Image).IsRequired().HasMaxLength(1000);
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.ToTable("Rooms");
            entity.HasKey(r => r.RoomId);
            entity.Property(r => r.RoomId).ValueGeneratedOnAdd();
            entity.Property(r => r.RoomTitle).IsRequired().HasMaxLength(200);
            entity.Property(r => r.RentPerDay).HasColumnType("decimal(10,2)");

            entity.HasOne<Hotel>()
                  .WithMany()
                  .HasForeignKey(r => r.HotelId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
