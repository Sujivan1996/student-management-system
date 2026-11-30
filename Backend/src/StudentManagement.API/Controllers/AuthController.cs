using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.API.Authentication;
using StudentManagement.BLL.Authentication;
using StudentManagement.Models.Authentication;

namespace StudentManagement.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    IUserAuthenticationService authenticationService,
    IJwtTokenIssuer tokenIssuer) : ControllerBase
{
    /// <summary>
    /// Creates a JWT access token for a valid account.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
    {
        var user = authenticationService.Authenticate(request.Username, request.Password);
        if (user is null)
        {
            return Unauthorized(new { message = "The username or password is incorrect." });
        }

        var token = tokenIssuer.Issue(user);
        return Ok(new LoginResponse(token.Value, token.ExpiresAt, user));
    }

    /// <summary>
    /// Registers a new Student account and creates its JWT access token.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<LoginResponse> Register([FromBody] RegisterRequest request)
    {
        var registration = authenticationService.Register(
            request.Username,
            request.DisplayName,
            request.Password);

        if (registration.UsernameIsUnavailable)
        {
            return Conflict(new { message = "This username is unavailable." });
        }

        var user = registration.User!;
        var token = tokenIssuer.Issue(user);
        return CreatedAtAction(nameof(GetCurrentUser), new LoginResponse(token.Value, token.ExpiresAt, user));
    }

    /// <summary>
    /// Returns the identity encoded in the caller's JWT.
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<AuthenticatedUser>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<AuthenticatedUser> GetCurrentUser()
    {
        var username = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(ClaimTypes.Name)
            ?? "Unknown user";
        var displayName = User.FindFirstValue(ClaimTypes.Name) ?? username;
        var roles = User.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToArray();

        return Ok(new AuthenticatedUser(username, displayName, roles));
    }

    /// <summary>
    /// A role-protected endpoint for verifying the Admin authorisation policy.
    /// </summary>
    [Authorize(Roles = ApplicationRoles.Admin)]
    [HttpGet("admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult VerifyAdminAccess()
    {
        return Ok(new { message = "Admin access granted." });
    }
}
