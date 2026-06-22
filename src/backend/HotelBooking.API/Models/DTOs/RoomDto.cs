using System.ComponentModel.DataAnnotations;

namespace HotelBooking.API.Models.DTOs;

public class RoomDto
{
    [Required(ErrorMessage = "HotelId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "HotelId must be a positive integer.")]
    public int HotelId { get; set; }

    [Required(ErrorMessage = "Room title is required.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Room title must be between 2 and 200 characters.")]
    public string RoomTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "FromDate is required.")]
    public DateTime FromDate { get; set; }

    [Required(ErrorMessage = "ToDate is required.")]
    public DateTime ToDate { get; set; }

    [Required(ErrorMessage = "RentPerDay is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "RentPerDay must be greater than 0.")]
    public decimal RentPerDay { get; set; }
}
