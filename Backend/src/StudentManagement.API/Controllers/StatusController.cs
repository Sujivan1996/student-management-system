using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace StudentManagement.API.Controllers;

/// <summary>
/// Supplies a lightweight endpoint for confirming that the API is running.
/// </summary>
[ApiController]
[Route("api/status")]
public sealed class StatusController : ControllerBase
{
    /// <summary>
    /// Returns the availability of the Student Management API.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType<StatusResponse>(StatusCodes.Status200OK)]
    public ActionResult<StatusResponse> Get()
    {
        return Ok(new StatusResponse("Student Management API is running."));
    }

    public sealed record StatusResponse(string Message);
}
