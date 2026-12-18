namespace PrimeVideo.Models;

public class AdminUserViewModel
{
    public IReadOnlyList<AdminUserRow> Users { get; init; } = [];
}

public class AdminUserRow
{
    public string Id { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Role { get; init; } = string.Empty;
}
