using EventPlatform.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace EventPlatform.Api.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public ActionResult<ApiHealthResponse> Get()
    {
        return Ok(new ApiHealthResponse("healthy", "event-platform-api"));
    }
}
