using EventPlatform.Api.Catalog;
using EventPlatform.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace EventPlatform.Api.Controllers;

[ApiController]
[Route("api/events")]
public sealed class EventsController(IEventCatalog catalog) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EventSummary>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await catalog.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EventSummary>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await catalog.FindByIdAsync(id, cancellationToken);

        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<EventSummary>> Create(CreateEventRequest request, CancellationToken cancellationToken)
    {
        var item = await catalog.CreateAsync(request, cancellationToken);
        if (item is null)
        {
            return BadRequest(new ProblemDetails { Detail = "The organizer was not found." });
        }

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }
}
