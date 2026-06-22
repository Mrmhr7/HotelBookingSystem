using HotelBooking.API.Models.DTOs;
using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Services.Interfaces;

public interface IRoomService
{
    Task<IEnumerable<Room>> GetAllRoomsAsync();
    Task<IEnumerable<Room>> GetRoomsByHotelAsync(int hotelId);
    Task<Room?> GetRoomByIdAsync(int id);
    Task<Room> CreateRoomAsync(RoomDto dto);
    Task<Room?> UpdateRoomAsync(int id, RoomDto dto);
    Task<bool> DeleteRoomAsync(int id);
}
