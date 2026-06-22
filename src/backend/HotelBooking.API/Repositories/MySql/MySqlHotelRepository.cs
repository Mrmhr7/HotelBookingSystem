using HotelBooking.API.Data;
using HotelBooking.API.Models.Entities;
using HotelBooking.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Repositories.MySql;

/// <summary>
/// MySQL-backed implementation of IHotelRepository using Entity Framework Core.
/// Register this in DependencyInjection.cs when switching from JSON to MySQL.
/// </summary>
public class MySqlHotelRepository : IHotelRepository
{
    private readonly AppDbContext _context;

    public MySqlHotelRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Hotel>> GetAllAsync()
        => await _context.Hotels.AsNoTracking().ToListAsync();

    public async Task<Hotel?> GetByIdAsync(int id)
        => await _context.Hotels.AsNoTracking().FirstOrDefaultAsync(h => h.HotelId == id);

    public async Task<Hotel> AddAsync(Hotel hotel)
    {
        _context.Hotels.Add(hotel);
        await _context.SaveChangesAsync();
        return hotel;
    }

    public async Task<Hotel?> UpdateAsync(int id, Hotel hotel)
    {
        var existing = await _context.Hotels.FindAsync(id);
        if (existing is null) return null;

        existing.HotelName = hotel.HotelName;
        existing.Address = hotel.Address;
        existing.Image = hotel.Image;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Hotels.FindAsync(id);
        if (existing is null) return false;

        _context.Hotels.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}
