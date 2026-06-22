using HotelBooking.API.Models.DTOs;
using HotelBooking.API.Models.Entities;
using HotelBooking.API.Repositories.Interfaces;
using HotelBooking.API.Services.Interfaces;

namespace HotelBooking.API.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;
    private readonly IHotelRepository _hotelRepository;

    public RoomService(IRoomRepository roomRepository, IHotelRepository hotelRepository)
    {
        _roomRepository = roomRepository;
        _hotelRepository = hotelRepository;
    }

    public Task<IEnumerable<Room>> GetAllRoomsAsync()
        => _roomRepository.GetAllAsync();

    public Task<IEnumerable<Room>> GetRoomsByHotelAsync(int hotelId)
        => _roomRepository.GetByHotelIdAsync(hotelId);

    public Task<Room?> GetRoomByIdAsync(int id)
        => _roomRepository.GetByIdAsync(id);

    public async Task<Room> CreateRoomAsync(RoomDto dto)
    {
        if (dto.ToDate <= dto.FromDate)
            throw new ArgumentException("ToDate must be after FromDate.");

        var hotel = await _hotelRepository.GetByIdAsync(dto.HotelId)
            ?? throw new KeyNotFoundException($"Hotel with ID {dto.HotelId} does not exist.");

        var room = new Room
        {
            HotelId = dto.HotelId,
            RoomTitle = dto.RoomTitle.Trim(),
            FromDate = dto.FromDate.Date,
            ToDate = dto.ToDate.Date,
            RentPerDay = dto.RentPerDay
        };
        return await _roomRepository.AddAsync(room);
    }

    public async Task<Room?> UpdateRoomAsync(int id, RoomDto dto)
    {
        if (dto.ToDate <= dto.FromDate)
            throw new ArgumentException("ToDate must be after FromDate.");

        var hotel = await _hotelRepository.GetByIdAsync(dto.HotelId)
            ?? throw new KeyNotFoundException($"Hotel with ID {dto.HotelId} does not exist.");

        var room = new Room
        {
            HotelId = dto.HotelId,
            RoomTitle = dto.RoomTitle.Trim(),
            FromDate = dto.FromDate.Date,
            ToDate = dto.ToDate.Date,
            RentPerDay = dto.RentPerDay
        };
        return await _roomRepository.UpdateAsync(id, room);
    }

    public Task<bool> DeleteRoomAsync(int id)
        => _roomRepository.DeleteAsync(id);
}
