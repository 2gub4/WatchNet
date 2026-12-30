using System.Collections.Frozen;

namespace WatchNet.Shared.Validation;

public static class ReservedUserNames
{
    public static readonly FrozenSet<string> All = new[]
    {
        "me",
        "lists",
        "list",
        "rating",
        "ratings",
        "profile",
        "settings",
    }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    public static bool IsReserved(string? username) =>
        !string.IsNullOrWhiteSpace(username) && All.Contains(username.Trim());
}
