namespace HotelBooking.API.Models.Entities;

public class Room
{
    public int RoomId { get; set; }
    public int HotelId { get; set; }
    public string RoomTitle { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public decimal RentPerDay { get; set; }
}
