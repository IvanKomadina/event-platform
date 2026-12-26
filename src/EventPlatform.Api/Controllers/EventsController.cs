using EventPlatform.Api.Catalog;
using EventPlatform.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace EventPlatform.Api.Controllers;

[ApiController]
[Route("api/events")]
public sealed class EventsController(IEventCatalog catalog) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<EventSummary>> GetAll()
    {
        return Ok(catalog.GetAll());
    }

    [HttpGet("{id:guid}")]
    public ActionResult<EventSummary> GetById(Guid id)
    {
        var item = catalog.FindById(id);

        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }
}
