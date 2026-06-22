using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTOs;
using HotelBooking.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    /// <summary>Returns all rooms.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var rooms = await _roomService.GetAllRoomsAsync();
        return Ok(ApiResponse<object>.Ok(rooms, "Rooms retrieved successfully."));
    }

    /// <summary>Returns all rooms for a specific hotel.</summary>
    [HttpGet("hotel/{hotelId:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByHotel(int hotelId)
    {
        var rooms = await _roomService.GetRoomsByHotelAsync(hotelId);
        return Ok(ApiResponse<object>.Ok(rooms, $"Rooms for hotel {hotelId} retrieved successfully."));
    }

    /// <summary>Returns a single room by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var room = await _roomService.GetRoomByIdAsync(id);
        if (room is null)
            return NotFound(ApiResponse<object>.Fail($"Room with ID {id} was not found."));

        return Ok(ApiResponse<object>.Ok(room, "Room retrieved successfully."));
    }

    /// <summary>Creates a new room.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] RoomDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed."));

        var room = await _roomService.CreateRoomAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = room.RoomId },
            ApiResponse<object>.Ok(room, "Room created successfully."));
    }

    /// <summary>Updates an existing room.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] RoomDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail("Validation failed."));

        var room = await _roomService.UpdateRoomAsync(id, dto);
        if (room is null)
            return NotFound(ApiResponse<object>.Fail($"Room with ID {id} was not found."));

        return Ok(ApiResponse<object>.Ok(room, "Room updated successfully."));
    }

    /// <summary>Deletes a room by ID.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _roomService.DeleteRoomAsync(id);
        if (!deleted)
            return NotFound(ApiResponse<object>.Fail($"Room with ID {id} was not found."));

        return Ok(ApiResponse<object>.Ok((object)null!, "Room deleted successfully."));
    }
}
