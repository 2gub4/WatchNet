using WatchNet.Data.Enums;

namespace WatchNet.Shared.Utilities;

public static class MediaTypeParser
{
    public static bool TryParse(
        string? value,
        out MediaType mediaType,
        bool allowPerson = false
    )
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            mediaType = default;
            return false;
        }

        switch (value.Trim().ToLowerInvariant())
        {
            case "movie":
            case "movies":
                mediaType = MediaType.Movie;
                return true;
            case "tv":
            case "tvseries":
            case "tv-series":
            case "tvshow":
            case "tvshows":
            case "tv-show":
            case "tv-shows":
                mediaType = MediaType.TvSeries;
                return true;
            case "person" or "people" when allowPerson:
                mediaType = MediaType.Person;
                return true;
            default:
                mediaType = default;
                return false;
        }
    }
}
