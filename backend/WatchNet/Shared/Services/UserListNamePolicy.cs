namespace WatchNet.Shared.Services;

public static class UserListNamePolicy
{
    private static readonly HashSet<string> ReservedNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "Do obejrzenia",
        "Ulubione",
        "Obejrzane",
        "Ocenione",
        "Watchlist",
        "To Watch",
        "ToWatch",
        "Favorites",
        "Favourites",
        "Watched",
        "Seen",
        "Rated",
        "Rated Movies",
        "RatedMovies",
    };

    public static (string?, string?) ValidateInput(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return (null, "Name cannot be empty.");

        var trimmed = name.Trim();

        if (trimmed.Length < 2)
            return (null, "Name of a list must be at least 2 characters.");

        if (trimmed.Length > 100)
            return (null, "Name of a list cannot exceed 100 characters.");

        if (ReservedNames.Contains(trimmed))
            return (null, "Cannot assign reserved name for a list.");

        return (trimmed, null);
    }
}
