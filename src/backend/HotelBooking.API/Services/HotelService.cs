using HotelBooking.API.Models.DTOs;
using HotelBooking.API.Models.Entities;
using HotelBooking.API.Repositories.Interfaces;
using HotelBooking.API.Services.Interfaces;

namespace HotelBooking.API.Services;

public class HotelService : IHotelService
{
    private readonly IHotelRepository _hotelRepository;

    public HotelService(IHotelRepository hotelRepository)
    {
        _hotelRepository = hotelRepository;
    }

    public Task<IEnumerable<Hotel>> GetAllHotelsAsync()
        => _hotelRepository.GetAllAsync();

    public Task<Hotel?> GetHotelByIdAsync(int id)
        => _hotelRepository.GetByIdAsync(id);

    public Task<Hotel> CreateHotelAsync(HotelDto dto)
    {
        var hotel = new Hotel
        {
            HotelName = dto.HotelName.Trim(),
            Address = dto.Address.Trim(),
            Image = dto.Image.Trim()
        };
        return _hotelRepository.AddAsync(hotel);
    }

    public Task<Hotel?> UpdateHotelAsync(int id, HotelDto dto)
    {
        var hotel = new Hotel
        {
            HotelName = dto.HotelName.Trim(),
            Address = dto.Address.Trim(),
            Image = dto.Image.Trim()
        };
        return _hotelRepository.UpdateAsync(id, hotel);
    }

    public Task<bool> DeleteHotelAsync(int id)
        => _hotelRepository.DeleteAsync(id);
}
