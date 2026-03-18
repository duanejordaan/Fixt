using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers;

/// <summary>
/// API status and information endpoints.
/// </summary>
public class StatusController : ApiController
{
    /// <summary>
    /// Get API status information.
    /// </summary>
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Status = "Running",
            Service = "Fixt API",
            Version = "1.0.0",
            Timestamp = DateTime.UtcNow
        });
    }
}
