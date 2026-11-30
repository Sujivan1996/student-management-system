namespace StudentManagement.Models.Authentication;

/// <summary>
/// Persisted credentials. This type must never be returned from an API endpoint.
/// </summary>
public sealed class UserAccount
{
    public string Username { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;

    public string PasswordHash { get; init; } = string.Empty;

    public string PasswordSalt { get; init; } = string.Empty;

    public List<string> Roles { get; init; } = [];
}
