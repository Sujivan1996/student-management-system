namespace StudentManagement.API.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Authentication:Jwt";

    public string Issuer { get; init; } = string.Empty;

    public string Audience { get; init; } = string.Empty;

    public string SigningKey { get; init; } = string.Empty;

    public int ExpirationMinutes { get; init; } = 60;

    public void EnsureValid()
    {
        if (string.IsNullOrWhiteSpace(Issuer) || string.IsNullOrWhiteSpace(Audience))
        {
            throw new InvalidOperationException("Authentication:Jwt must define both Issuer and Audience.");
        }

        if (SigningKey.Length < 32)
        {
            throw new InvalidOperationException(
                "Authentication:Jwt:SigningKey must be at least 32 characters long.");
        }

        if (ExpirationMinutes is < 1 or > 1_440)
        {
            throw new InvalidOperationException(
                "Authentication:Jwt:ExpirationMinutes must be between 1 and 1440.");
        }
    }
}
