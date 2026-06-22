using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTOs;
using HotelBooking.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelController : ControllerBase
{
    private readonly IHotelService _hotelService;

    public HotelController(IHotelService hotelService)
    {
        _hotelService = hotelService;
    }

    /// <summary>Returns all hotels.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var hotels = await _hotelService.GetAllHotelsAsync();
        return Ok(ApiResponse<object>.Ok(hotels, "Hotels retrieved successfully."));
    }

    /// <summary>Returns a single hotel by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var hotel = await _hotelService.GetHotelByIdAsync(id);
        if (hotel is null)
            return NotFound(ApiResponse<object>.Fail($"Hotel with ID {id} was not found."));

        return Ok(ApiResponse<object>.Ok(hotel, "Hotel retrieved successfully."));
    }

    /// <summary>Creates a new hotel.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] HotelDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed."));

        var hotel = await _hotelService.CreateHotelAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = hotel.HotelId },
            ApiResponse<object>.Ok(hotel, "Hotel created successfully."));
    }

    /// <summary>Updates an existing hotel.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] HotelDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed."));

        var hotel = await _hotelService.UpdateHotelAsync(id, dto);
        if (hotel is null)
            return NotFound(ApiResponse<object>.Fail($"Hotel with ID {id} was not found."));

        return Ok(ApiResponse<object>.Ok(hotel, "Hotel updated successfully."));
    }

    /// <summary>Deletes a hotel by ID.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _hotelService.DeleteHotelAsync(id);
        if (!deleted)
            return NotFound(ApiResponse<object>.Fail($"Hotel with ID {id} was not found."));

        return Ok(ApiResponse<object>.Ok((object)null!, "Hotel deleted successfully."));
    }
}
