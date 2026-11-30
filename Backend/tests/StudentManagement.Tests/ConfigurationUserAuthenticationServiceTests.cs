using StudentManagement.BLL.Authentication;
using StudentManagement.Models.Authentication;

namespace StudentManagement.Tests;

public sealed class ConfigurationUserAuthenticationServiceTests
{
    private readonly ConfigurationUserAuthenticationService service = new(
    [
        new ConfiguredUser
        {
            Username = "admin",
            DisplayName = "System Administrator",
            Password = "AdminPassword!42",
            Roles = [ApplicationRoles.Admin],
        },
    ],
    new InMemoryUserAccountRepository());

    [Fact]
    public void Authenticate_WithValidCredentials_ReturnsTheConfiguredIdentityAndRole()
    {
        var result = service.Authenticate("ADMIN", "AdminPassword!42");

        Assert.NotNull(result);
        Assert.Equal("admin", result.Username);
        Assert.Equal("System Administrator", result.DisplayName);
        Assert.Contains(ApplicationRoles.Admin, result.Roles);
    }

    [Fact]
    public void Authenticate_WithIncorrectPassword_ReturnsNull()
    {
        var result = service.Authenticate("admin", "incorrect-password");

        Assert.Null(result);
    }

    [Fact]
    public void Register_CreatesAStudentAccountThatCanThenLogIn()
    {
        var registration = service.Register("new.student", "New Student", "CorrectPassword!42");
        var login = service.Authenticate("new.student", "CorrectPassword!42");

        Assert.False(registration.UsernameIsUnavailable);
        Assert.NotNull(registration.User);
        Assert.Contains(ApplicationRoles.Student, registration.User.Roles);
        Assert.NotNull(login);
        Assert.Contains(ApplicationRoles.Student, login.Roles);
    }

    private sealed class InMemoryUserAccountRepository : StudentManagement.DAL.Authentication.IUserAccountRepository
    {
        private readonly List<StudentManagement.Models.Authentication.UserAccount> accounts = [];

        public StudentManagement.Models.Authentication.UserAccount? FindByUsername(string username)
        {
            return accounts.FirstOrDefault(account =>
                string.Equals(account.Username, username, StringComparison.OrdinalIgnoreCase));
        }

        public bool TryAdd(StudentManagement.Models.Authentication.UserAccount account)
        {
            if (FindByUsername(account.Username) is not null)
            {
                return false;
            }

            accounts.Add(account);
            return true;
        }
    }
}
