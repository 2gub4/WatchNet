using System.Collections.Frozen;

namespace WatchNet.Models.Lists;

public static class ReservedListNames
{
    public static readonly FrozenSet<string> All = new[]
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
    }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    public static string ToSqlLowerList() =>
        string.Join(
            ", ",
            All.Select(name => $"'{name.Trim().ToLowerInvariant().Replace("'", "''")}'")
                .Order(StringComparer.Ordinal)
        );
}

