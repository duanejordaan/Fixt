using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers;

/// <summary>
/// Base controller for all API controllers.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public abstract class ApiController : ControllerBase
{
}
