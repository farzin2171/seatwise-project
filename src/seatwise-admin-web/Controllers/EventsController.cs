using Microsoft.AspNetCore.Mvc;
using seatwise_admin_web.Services;

namespace seatwise_admin_web.Controllers;

[ApiController]
[Route("[controller]")]
public class EventsController(IEventService eventService) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var result = await eventService.GetByIdAsync(id);
        return result is null ? NotFound() : Ok(result);
    }
}
