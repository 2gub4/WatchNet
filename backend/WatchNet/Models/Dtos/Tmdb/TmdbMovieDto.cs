using System.Text.Json.Serialization;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbMovieDto : ITmdbMediaDto
{
    [JsonPropertyName("id")]
    public int TmdbId { get; init; }

    [JsonPropertyName("imdb_id")]
    public string ImdbId { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("original_title")]
    public string OriginalTitle { get; init; } = string.Empty;

    [JsonPropertyName("release_date")]
    public DateOnly ReleaseDate { get; init; }

    [JsonPropertyName("poster_path")]
    public string PosterPath { get; init; } = string.Empty;

    public static string MediaType => "movie";
}
