using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models.Authentication;

/// <summary>
/// Credentials submitted to create an authenticated session.
/// </summary>
public sealed class LoginRequest
{
    [Required]
    [StringLength(128)]
    public string Username { get; init; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string Password { get; init; } = string.Empty;
}

/// <summary>
/// Information required to create a student account.
/// </summary>
public sealed class RegisterRequest
{
    [Required]
    [StringLength(128)]
    [RegularExpression("^[A-Za-z0-9._-]+$")]
    public string Username { get; init; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string DisplayName { get; init; } = string.Empty;

    [Required]
    [StringLength(256, MinimumLength = 12)]
    public string Password { get; init; } = string.Empty;
}

/// <summary>
/// The identity information included in a login response and available to clients.
/// </summary>
public sealed record AuthenticatedUser(
    string Username,
    string DisplayName,
    IReadOnlyList<string> Roles);

/// <summary>
/// A successful JWT login response.
/// </summary>
public sealed record LoginResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    AuthenticatedUser User);
