using System.Security.Cryptography;
using System.Text;
using StudentManagement.DAL.Authentication;
using StudentManagement.Models.Authentication;

namespace StudentManagement.BLL.Authentication;

/// <summary>
/// Authenticates the explicitly configured development accounts.
/// Replace this service with a password-hash-backed repository when user persistence is introduced.
/// </summary>
public sealed class ConfigurationUserAuthenticationService : IUserAuthenticationService
{
    private readonly IReadOnlyDictionary<string, ConfiguredUser> users;
    private readonly IUserAccountRepository userAccountRepository;

    public ConfigurationUserAuthenticationService(
        IEnumerable<ConfiguredUser> configuredUsers,
        IUserAccountRepository userAccountRepository)
    {
        users = configuredUsers
            .Where(user => !string.IsNullOrWhiteSpace(user.Username))
            .ToDictionary(user => user.Username, StringComparer.OrdinalIgnoreCase);
        this.userAccountRepository = userAccountRepository;
    }

    public AuthenticatedUser? Authenticate(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            return null;
        }

        var normalizedUsername = username.Trim();
        if (users.TryGetValue(normalizedUsername, out var configuredUser))
        {
            return PasswordsMatch(configuredUser.Password, password)
                ? ToAuthenticatedUser(configuredUser)
                : null;
        }

        var registeredUser = userAccountRepository.FindByUsername(normalizedUsername);
        return registeredUser is not null && PasswordHashMatches(registeredUser, password)
            ? ToAuthenticatedUser(registeredUser)
            : null;
    }

    public RegistrationResult Register(string username, string displayName, string password)
    {
        var normalizedUsername = username.Trim();
        if (users.ContainsKey(normalizedUsername))
        {
            return RegistrationResult.UsernameUnavailable();
        }

        var salt = RandomNumberGenerator.GetBytes(16);
        var account = new UserAccount
        {
            Username = normalizedUsername,
            DisplayName = displayName.Trim(),
            PasswordSalt = Convert.ToBase64String(salt),
            PasswordHash = Convert.ToBase64String(CreatePasswordHash(password, salt)),
            Roles = [ApplicationRoles.Student],
        };

        return userAccountRepository.TryAdd(account)
            ? RegistrationResult.Success(ToAuthenticatedUser(account))
            : RegistrationResult.UsernameUnavailable();
    }

    private static AuthenticatedUser ToAuthenticatedUser(ConfiguredUser user)
    {
        return new AuthenticatedUser(
            user.Username,
            string.IsNullOrWhiteSpace(user.DisplayName) ? user.Username : user.DisplayName,
            NormaliseRoles(user.Roles));
    }

    private static AuthenticatedUser ToAuthenticatedUser(UserAccount user)
    {
        return new AuthenticatedUser(
            user.Username,
            string.IsNullOrWhiteSpace(user.DisplayName) ? user.Username : user.DisplayName,
            NormaliseRoles(user.Roles));
    }

    private static string[] NormaliseRoles(IEnumerable<string> roles)
    {
        return roles
            .Where(role => !string.IsNullOrWhiteSpace(role))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static bool PasswordsMatch(string expectedPassword, string providedPassword)
    {
        var expectedHash = SHA256.HashData(Encoding.UTF8.GetBytes(expectedPassword));
        var providedHash = SHA256.HashData(Encoding.UTF8.GetBytes(providedPassword));

        return CryptographicOperations.FixedTimeEquals(expectedHash, providedHash);
    }

    private static bool PasswordHashMatches(UserAccount account, string providedPassword)
    {
        try
        {
            var salt = Convert.FromBase64String(account.PasswordSalt);
            var expectedHash = Convert.FromBase64String(account.PasswordHash);
            var providedHash = CreatePasswordHash(providedPassword, salt);

            return CryptographicOperations.FixedTimeEquals(expectedHash, providedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static byte[] CreatePasswordHash(string password, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations: 210_000,
            hashAlgorithm: HashAlgorithmName.SHA512,
            outputLength: 32);
    }
}
