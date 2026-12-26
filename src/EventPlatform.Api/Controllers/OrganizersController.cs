using EventPlatform.Api.Contracts;
using EventPlatform.Api.Organizers;
using Microsoft.AspNetCore.Mvc;

namespace EventPlatform.Api.Controllers;

[ApiController]
[Route("api/organizers")]
public sealed class OrganizersController(IOrganizerDirectory directory) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<OrganizerProfile>> GetAll() => Ok(directory.GetAll());

    [HttpGet("{id:guid}")]
    public ActionResult<OrganizerProfile> GetById(Guid id)
    {
        var profile = directory.FindById(id);
        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpPost]
    public ActionResult<OrganizerProfile> Create(CreateOrganizerRequest request)
    {
        var profile = directory.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = profile.Id }, profile);
    }
}
