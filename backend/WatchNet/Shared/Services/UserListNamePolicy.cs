namespace WatchNet.Shared.Services;

public static class UserListNamePolicy
{
    private static readonly HashSet<string> ReservedNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "Favorites",
        "Watched",
        "ToWatch",
        "RatedMovies",
        "Ulubione",
        "Obejrzane",
        "Do obejrzenia",
        "Ocenione"
    };

    public static string ValidateAndNormalizeInput(string? name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        var trimmedName = name.Trim();

        if (trimmedName.Length > 128)
            throw new ArgumentException("Name of a list cannot exceed 128 characters", nameof(name));

        if (ReservedNames.Contains(trimmedName))
            throw new ArgumentException("Cannot assign system-reserved name for a list", nameof(name));

        return trimmedName;
    }
}
