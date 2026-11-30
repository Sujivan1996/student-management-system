using StudentManagement.Models.Authentication;

namespace StudentManagement.API.Authentication;

public interface IJwtTokenIssuer
{
    IssuedAccessToken Issue(AuthenticatedUser user);
}

public sealed record IssuedAccessToken(string Value, DateTimeOffset ExpiresAt);
