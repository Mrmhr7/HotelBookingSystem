using HotelBooking.API.Models.DTOs;
using HotelBooking.API.Repositories.Interfaces;
using HotelBooking.API.Services.Interfaces;

namespace HotelBooking.API.Services;

public class SearchService : ISearchService
{
    private readonly IHotelRepository _hotelRepository;
    private readonly IRoomRepository _roomRepository;

    public SearchService(IHotelRepository hotelRepository, IRoomRepository roomRepository)
    {
        _hotelRepository = hotelRepository;
        _roomRepository = roomRepository;
    }

    public async Task<IEnumerable<SearchResultDto>> SearchAvailableRoomsAsync(DateTime fromDate, DateTime toDate)
    {
        var requestFrom = fromDate.Date;
        var requestTo = toDate.Date;
        var numberOfDays = (requestTo - requestFrom).Days;

        var hotels = await _hotelRepository.GetAllAsync();
        var allRooms = await _roomRepository.GetAllAsync();

        var results = new List<SearchResultDto>();

        foreach (var hotel in hotels)
        {
            var availableRooms = allRooms
                .Where(r =>
                    r.HotelId == hotel.HotelId &&
                    requestFrom >= r.FromDate.Date &&
                    requestTo <= r.ToDate.Date)
                .Select(r => new AvailableRoomDto
                {
                    RoomId = r.RoomId,
                    RoomTitle = r.RoomTitle,
                    RentPerDay = r.RentPerDay,
                    NumberOfDays = numberOfDays,
                    TotalCost = numberOfDays * r.RentPerDay
                })
                .ToList();

            if (availableRooms.Count > 0)
            {
                results.Add(new SearchResultDto
                {
                    HotelId = hotel.HotelId,
                    HotelName = hotel.HotelName,
                    Address = hotel.Address,
                    Image = hotel.Image,
                    AvailableRooms = availableRooms
                });
            }
        }

        return results;
    }
}
