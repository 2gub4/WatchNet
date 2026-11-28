using WatchNet.Data.Enums;

namespace WatchNet.Shared.Utilities;

public static class MediaTypeParser
{
    public static bool TryParse(string value, out MediaType mediaType)
    {
        switch (value.Trim().ToLowerInvariant())
        {
            case "movie":
                mediaType = MediaType.Movie;
                return true;
            case "tv":
            case "tvseries":
            case "tv-series":
                mediaType = MediaType.TvSeries;
                return true;
            default:
                mediaType = default;
                return false;
        }
    }
}
