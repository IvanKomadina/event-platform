using EventPlatform.Api.Contracts;
using EventPlatform.Api.Inventory;
using Microsoft.AspNetCore.Mvc;

namespace EventPlatform.Api.Controllers;

[ApiController]
[Route("api/events/{eventId:guid}/ticket-tiers")]
public sealed class TicketTiersController(ITicketTierCatalog catalog) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TicketTierSummary>>> GetAll(Guid eventId, CancellationToken cancellationToken)
    {
        var tiers = await catalog.GetForEventAsync(eventId, cancellationToken);
        return tiers is null ? NotFound() : Ok(tiers);
    }

    [HttpGet("{tierId:guid}")]
    public async Task<ActionResult<TicketTierSummary>> GetById(Guid eventId, Guid tierId, CancellationToken cancellationToken)
    {
        var tier = await catalog.FindByIdAsync(eventId, tierId, cancellationToken);
        return tier is null ? NotFound() : Ok(tier);
    }

    [HttpPost]
    public async Task<ActionResult<TicketTierSummary>> Create(Guid eventId, CreateTicketTierRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var tier = await catalog.CreateAsync(eventId, request, cancellationToken);
            return tier is null ? NotFound() : CreatedAtAction(nameof(GetById), new { eventId, tierId = tier.Id }, tier);
        }
        catch (SeatPositionConflictException)
        {
            return Conflict(new ProblemDetails { Detail = "A seat position already exists for this event." });
        }
    }
}
