using System.Text.Json;
using StudentManagement.Models.Authentication;

namespace StudentManagement.DAL.Authentication;

/// <summary>
/// Development persistence for self-registered users. The backing file is excluded from source control.
/// </summary>
public sealed class FileUserAccountRepository : IUserAccountRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
    };

    private readonly object fileLock = new();
    private readonly string filePath;

    public FileUserAccountRepository(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("A user account file path is required.", nameof(filePath));
        }

        this.filePath = filePath;
    }

    public UserAccount? FindByUsername(string username)
    {
        lock (fileLock)
        {
            return ReadAccounts().FirstOrDefault(
                account => string.Equals(account.Username, username, StringComparison.OrdinalIgnoreCase));
        }
    }

    public bool TryAdd(UserAccount account)
    {
        lock (fileLock)
        {
            var accounts = ReadAccounts();
            if (accounts.Any(existing =>
                string.Equals(existing.Username, account.Username, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            accounts.Add(account);
            WriteAccounts(accounts);
            return true;
        }
    }

    private List<UserAccount> ReadAccounts()
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<UserAccount>>(json, JsonOptions)
            ?? throw new InvalidOperationException("The registered-user store is invalid.");
    }

    private void WriteAccounts(List<UserAccount> accounts)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var temporaryPath = $"{filePath}.{Guid.NewGuid():N}.tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(accounts, JsonOptions));
        File.Move(temporaryPath, filePath, overwrite: true);
    }
}
