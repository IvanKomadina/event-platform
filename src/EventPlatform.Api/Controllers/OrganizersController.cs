using EventPlatform.Api.Contracts;
using EventPlatform.Api.Organizers;
using Microsoft.AspNetCore.Mvc;

namespace EventPlatform.Api.Controllers;

[ApiController]
[Route("api/organizers")]
public sealed class OrganizersController(IOrganizerDirectory directory) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrganizerProfile>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await directory.GetAllAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrganizerProfile>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var profile = await directory.FindByIdAsync(id, cancellationToken);
        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpPost]
    public async Task<ActionResult<OrganizerProfile>> Create(CreateOrganizerRequest request, CancellationToken cancellationToken)
    {
        var profile = await directory.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = profile.Id }, profile);
    }
}
