using StudentManagement.Models.Authentication;

namespace StudentManagement.DAL.Authentication;

public interface IUserAccountRepository
{
    UserAccount? FindByUsername(string username);

    /// <summary>
    /// Adds an account only when its username is still available.
    /// </summary>
    bool TryAdd(UserAccount account);
}
