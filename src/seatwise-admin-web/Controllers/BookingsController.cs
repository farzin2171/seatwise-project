using Microsoft.AspNetCore.Mvc;
using seatwise_admin_web.Dtos;
using seatwise_admin_web.Services;

namespace seatwise_admin_web.Controllers;

[ApiController]
[Route("[controller]")]
public class BookingsController(IBookingService bookingService) : ControllerBase
{
    [HttpPost("{eventId:int}")]
    public async Task<IActionResult> Create([FromRoute] int eventId, [FromBody] BookingRequest request)
    {
        if (request.TicketIds is null || request.TicketIds.Length == 0)
            return BadRequest(new { title = "ticketIds must contain at least one ticket" });

        var (booking, conflictingIds) = await bookingService.CreateAsync(eventId, request);

        if (conflictingIds is not null)
            return Conflict(new { title = "One or more tickets are not available", conflictingTicketIds = conflictingIds });

        return Ok(booking);
    }
}
