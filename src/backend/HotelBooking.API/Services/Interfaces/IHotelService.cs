using HotelBooking.API.Models.DTOs;
using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Services.Interfaces;

public interface IHotelService
{
    Task<IEnumerable<Hotel>> GetAllHotelsAsync();
    Task<Hotel?> GetHotelByIdAsync(int id);
    Task<Hotel> CreateHotelAsync(HotelDto dto);
    Task<Hotel?> UpdateHotelAsync(int id, HotelDto dto);
    Task<bool> DeleteHotelAsync(int id);
}
