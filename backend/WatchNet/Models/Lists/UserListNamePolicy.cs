namespace WatchNet.Models.Lists;

public static class UserListNamePolicy
{
    private static readonly HashSet<string> ReservedNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "Do obejrzenia",
        "Ulubione",
        "Obejrzane",
        "Ocenione",
        "Ocenione Produkcje",
        "OcenioneProdukcje",
        "Watchlist",
        "To Watch",
        "ToWatch",
        "Favorites",
        "Favourites",
        "Watched",
        "Seen",
        "Rated",
        "Rated Media",
        "RatedMedia",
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

    public static string ResolveUniqueName(
        string incomingName,
        IEnumerable<string> existingMatchingNames
    )
    {
        var existingSet = new HashSet<string>(
            existingMatchingNames,
            StringComparer.OrdinalIgnoreCase
        );

        if (!existingSet.Contains(incomingName))
            return incomingName;

        var maxSuffix = 1;
        var prefix = $"{incomingName} ";

        foreach (var existingName in existingSet)
        {
            if (existingName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                var suffixPart = existingName.AsSpan(prefix.Length);

                if (int.TryParse(suffixPart, out var number) && number > maxSuffix)
                {
                    maxSuffix = number;
                }
            }
        }

        return $"{incomingName} {maxSuffix + 1}";
    }
}
