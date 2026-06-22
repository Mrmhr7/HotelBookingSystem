using HotelBooking.API.Data;
using HotelBooking.API.Models.Entities;
using HotelBooking.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Repositories.MySql;

/// <summary>
/// MySQL-backed implementation of IRoomRepository using Entity Framework Core.
/// Register this in DependencyInjection.cs when switching from JSON to MySQL.
/// </summary>
public class MySqlRoomRepository : IRoomRepository
{
    private readonly AppDbContext _context;

    public MySqlRoomRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Room>> GetAllAsync()
        => await _context.Rooms.AsNoTracking().ToListAsync();

    public async Task<IEnumerable<Room>> GetByHotelIdAsync(int hotelId)
        => await _context.Rooms.AsNoTracking().Where(r => r.HotelId == hotelId).ToListAsync();

    public async Task<Room?> GetByIdAsync(int id)
        => await _context.Rooms.AsNoTracking().FirstOrDefaultAsync(r => r.RoomId == id);

    public async Task<Room> AddAsync(Room room)
    {
        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();
        return room;
    }

    public async Task<Room?> UpdateAsync(int id, Room room)
    {
        var existing = await _context.Rooms.FindAsync(id);
        if (existing is null) return null;

        existing.HotelId = room.HotelId;
        existing.RoomTitle = room.RoomTitle;
        existing.FromDate = room.FromDate;
        existing.ToDate = room.ToDate;
        existing.RentPerDay = room.RentPerDay;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Rooms.FindAsync(id);
        if (existing is null) return false;

        _context.Rooms.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}
