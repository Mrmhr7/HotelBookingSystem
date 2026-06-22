using System.ComponentModel.DataAnnotations;

namespace HotelBooking.API.Models.DTOs;

public class HotelDto
{
    [Required(ErrorMessage = "Hotel name is required.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Hotel name must be between 2 and 200 characters.")]
    public string HotelName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "Address must be between 5 and 500 characters.")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Image URL is required.")]
    [Url(ErrorMessage = "Image must be a valid URL.")]
    public string Image { get; set; } = string.Empty;
}
