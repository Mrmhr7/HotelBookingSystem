namespace HotelBooking.API.Models.DTOs;

public class SearchResultDto
{
    public int HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public List<AvailableRoomDto> AvailableRooms { get; set; } = new();
}

public class AvailableRoomDto
{
    public int RoomId { get; set; }
    public string RoomTitle { get; set; } = string.Empty;
    public decimal RentPerDay { get; set; }
    public int NumberOfDays { get; set; }
    public decimal TotalCost { get; set; }
}
