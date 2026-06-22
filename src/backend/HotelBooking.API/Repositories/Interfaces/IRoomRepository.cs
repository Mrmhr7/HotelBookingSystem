using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Repositories.Interfaces;

public interface IRoomRepository
{
    Task<IEnumerable<Room>> GetAllAsync();
    Task<IEnumerable<Room>> GetByHotelIdAsync(int hotelId);
    Task<Room?> GetByIdAsync(int id);
    Task<Room> AddAsync(Room room);
    Task<Room?> UpdateAsync(int id, Room room);
    Task<bool> DeleteAsync(int id);
}
