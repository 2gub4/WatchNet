namespace WatchNet.Data.Enums;

public enum MediaType
{
    Movie = 0,
    TvSeries = 1,
    Person = 2,
}

public static class MediaTypeExtensions
{
    public static string ToTmdbPath(this MediaType mediaType) =>
        mediaType switch
        {
            MediaType.Movie => "movie",
            MediaType.TvSeries => "tv",
            MediaType.Person => "person",
            _ => throw new ArgumentOutOfRangeException(
                nameof(mediaType),
                mediaType,
                "Unsupported media type."
            ),
        };
}
