using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Repositories.Interfaces;

public interface IHotelRepository
{
    Task<IEnumerable<Hotel>> GetAllAsync();
    Task<Hotel?> GetByIdAsync(int id);
    Task<Hotel> AddAsync(Hotel hotel);
    Task<Hotel?> UpdateAsync(int id, Hotel hotel);
    Task<bool> DeleteAsync(int id);
}
