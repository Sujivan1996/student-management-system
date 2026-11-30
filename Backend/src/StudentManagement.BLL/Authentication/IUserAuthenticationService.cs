using StudentManagement.Models.Authentication;

namespace StudentManagement.BLL.Authentication;

public interface IUserAuthenticationService
{
    /// <summary>
    /// Verifies credentials and returns the user's public identity, or <see langword="null"/> when invalid.
    /// </summary>
    AuthenticatedUser? Authenticate(string username, string password);

    /// <summary>
    /// Creates a Student account when the username is still available.
    /// </summary>
    RegistrationResult Register(string username, string displayName, string password);
}

public sealed record RegistrationResult(AuthenticatedUser? User, bool UsernameIsUnavailable)
{
    public static RegistrationResult UsernameUnavailable() => new(null, true);

    public static RegistrationResult Success(AuthenticatedUser user) => new(user, false);
}
