using EventPlatform.Api.Contracts;
using EventPlatform.Api.Reservations;
using Microsoft.AspNetCore.Mvc;

namespace EventPlatform.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class HoldsController(IHoldService holds) : ControllerBase
{
    [HttpPost("events/{eventId:guid}/ticket-tiers/{tierId:guid}/holds")]
    public async Task<ActionResult<HoldSummary>> Create(
        Guid eventId, Guid tierId, CreateHoldRequest request, CancellationToken cancellationToken)
    {
        var result = await holds.CreateAsync(eventId, tierId, request, cancellationToken);
        switch (result.Outcome)
        {
            case HoldOutcome.Created:
                return CreatedAtAction(nameof(GetById), new { holdId = result.Hold!.Id }, result.Hold);
            case HoldOutcome.TierNotFound:
                return NotFound();
            case HoldOutcome.InvalidSelection:
                return BadRequest(new ProblemDetails { Detail = result.Message });
            case HoldOutcome.Unavailable:
                return Conflict(new ProblemDetails { Detail = result.Message });
            default:
                throw new InvalidOperationException("Unknown hold outcome.");
        }
    }

    [HttpGet("holds/{holdId:guid}")]
    public async Task<ActionResult<HoldSummary>> GetById(Guid holdId, CancellationToken cancellationToken)
    {
        var hold = await holds.FindAsync(holdId, cancellationToken);
        return hold is null ? NotFound() : Ok(hold);
    }

    [HttpDelete("holds/{holdId:guid}")]
    public async Task<ActionResult<HoldSummary>> Release(Guid holdId, CancellationToken cancellationToken)
    {
        var hold = await holds.ReleaseAsync(holdId, cancellationToken);
        return hold is null ? NotFound() : Ok(hold);
    }

    [HttpGet("events/{eventId:guid}/ticket-tiers/{tierId:guid}/availability")]
    public async Task<ActionResult<TierAvailability>> Availability(Guid eventId, Guid tierId, CancellationToken cancellationToken)
    {
        var availability = await holds.GetAvailabilityAsync(eventId, tierId, cancellationToken);
        return availability is null ? NotFound() : Ok(availability);
    }
}
