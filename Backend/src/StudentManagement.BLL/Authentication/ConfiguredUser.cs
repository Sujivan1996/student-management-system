namespace StudentManagement.BLL.Authentication;

/// <summary>
/// A development-only account loaded from configuration until persistent user management is added.
/// </summary>
public sealed class ConfiguredUser
{
    public string Username { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;

    public List<string> Roles { get; init; } = [];
}
