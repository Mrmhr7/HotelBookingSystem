using HotelBooking.API.Models.DTOs;

namespace HotelBooking.API.Services.Interfaces;

public interface ISearchService
{
    Task<IEnumerable<SearchResultDto>> SearchAvailableRoomsAsync(DateTime fromDate, DateTime toDate);
}
