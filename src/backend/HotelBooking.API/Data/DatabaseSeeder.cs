using HotelBooking.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Data;

/// <summary>
/// Seeds the MySQL database with initial hotel and room data.
/// Run with: dotnet run -- seed
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext context, ILogger logger)
    {
        logger.LogInformation("Applying migrations...");
        await context.Database.MigrateAsync();

        if (await context.Hotels.AnyAsync())
        {
            logger.LogInformation("Database already seeded. Skipping.");
            return;
        }

        logger.LogInformation("Seeding hotels...");

        var hotels = new List<Hotel>
        {
            new() { HotelName = "Hotel Paradise",  Address = "123 Ocean Drive, Miami, FL 33139",           Image = "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800" },
            new() { HotelName = "Hotel Royal",     Address = "456 King Street, New York, NY 10001",         Image = "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?w=800" },
            new() { HotelName = "Hotel Grand",     Address = "789 Grand Boulevard, Los Angeles, CA 90001",  Image = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=800" }
        };

        context.Hotels.AddRange(hotels);
        await context.SaveChangesAsync();

        logger.LogInformation("Seeding rooms...");

        var hotelParadise = hotels[0];
        var hotelRoyal    = hotels[1];
        var hotelGrand    = hotels[2];

        var rooms = new List<Room>
        {
            new() { HotelId = hotelParadise.HotelId, RoomTitle = "Ocean View Suite",      FromDate = new DateTime(2025, 1, 1),  ToDate = new DateTime(2025, 12, 31), RentPerDay = 250 },
            new() { HotelId = hotelParadise.HotelId, RoomTitle = "Deluxe Double Room",    FromDate = new DateTime(2025, 3, 1),  ToDate = new DateTime(2025, 11, 30), RentPerDay = 150 },
            new() { HotelId = hotelParadise.HotelId, RoomTitle = "Family Suite",          FromDate = new DateTime(2025, 6, 1),  ToDate = new DateTime(2025, 8, 31),  RentPerDay = 350 },
            new() { HotelId = hotelRoyal.HotelId,    RoomTitle = "Executive Suite",       FromDate = new DateTime(2025, 1, 1),  ToDate = new DateTime(2025, 12, 31), RentPerDay = 400 },
            new() { HotelId = hotelRoyal.HotelId,    RoomTitle = "Standard Room",         FromDate = new DateTime(2025, 4, 1),  ToDate = new DateTime(2025, 10, 31), RentPerDay = 120 },
            new() { HotelId = hotelRoyal.HotelId,    RoomTitle = "Penthouse Suite",       FromDate = new DateTime(2025, 7, 1),  ToDate = new DateTime(2025, 9, 30),  RentPerDay = 750 },
            new() { HotelId = hotelGrand.HotelId,    RoomTitle = "Hollywood Suite",       FromDate = new DateTime(2025, 1, 1),  ToDate = new DateTime(2025, 12, 31), RentPerDay = 300 },
            new() { HotelId = hotelGrand.HotelId,    RoomTitle = "Classic Room",          FromDate = new DateTime(2025, 2, 1),  ToDate = new DateTime(2025, 11, 30), RentPerDay = 100 },
            new() { HotelId = hotelGrand.HotelId,    RoomTitle = "Poolside Cabana",       FromDate = new DateTime(2025, 5, 1),  ToDate = new DateTime(2025, 9, 30),  RentPerDay = 200 }
        };

        context.Rooms.AddRange(rooms);
        await context.SaveChangesAsync();

        logger.LogInformation("Seeding complete. {HotelCount} hotels and {RoomCount} rooms inserted.",
            hotels.Count, rooms.Count);
    }
}
