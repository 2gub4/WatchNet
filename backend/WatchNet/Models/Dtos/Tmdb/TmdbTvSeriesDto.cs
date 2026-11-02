using System.Text.Json.Serialization;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbTvSeriesDto : ITmdbMediaDto
{
    [JsonPropertyName("id")]
    public int TmdbId { get; init; }

    [JsonPropertyName("external_ids")]
    public ExternalIds ExternalIds{ get; init; } = new();

    [JsonIgnore]
    public string ImdbId => ExternalIds?.ImdbId ?? string.Empty;

    [JsonPropertyName("name")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("original_name")]
    public string OriginalTitle { get; init; } = string.Empty;

    [JsonPropertyName("poster_path")]
    public string PosterPath { get; init; } = string.Empty;

    [JsonPropertyName("first_air_date")]
    public DateOnly ReleaseDate { get; init; }

    public static string MediaType => "tv";
}
