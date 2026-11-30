namespace StudentManagement.API.Authentication;

public sealed class UserStoreOptions
{
    public const string SectionName = "Authentication:UserStore";

    public string Path { get; init; } = string.Empty;

    public void EnsureValid()
    {
        if (string.IsNullOrWhiteSpace(Path))
        {
            throw new InvalidOperationException("Authentication:UserStore:Path is required.");
        }
    }
}
