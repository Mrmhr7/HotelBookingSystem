using HotelBooking.API.Helpers;
using HotelBooking.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly ISearchService _searchService;

    public SearchController(ISearchService searchService)
    {
        _searchService = searchService;
    }

    /// <summary>
    /// Search for hotels with available rooms in the given date range.
    /// A room is available when: fromDate >= Room.FromDate AND toDate &lt;= Room.ToDate.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate)
    {
        if (fromDate == default || toDate == default)
            return BadRequest(ApiResponse<object>.Fail("Both fromDate and toDate are required."));

        if (toDate <= fromDate)
            return BadRequest(ApiResponse<object>.Fail("toDate must be after fromDate."));

        var results = await _searchService.SearchAvailableRoomsAsync(fromDate, toDate);
        return Ok(ApiResponse<object>.Ok(results, "Search completed successfully."));
    }
}
