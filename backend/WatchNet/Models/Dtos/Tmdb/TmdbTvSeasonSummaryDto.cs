using System.Text.Json.Serialization;
using WatchNet.Models.Dtos.Tmdb.Converters;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbTvSeasonSummaryDto
{
    [JsonPropertyName("id")]
    public int TmdbId { get; init; }

    [JsonPropertyName("season_number")]
    public int SeasonNumber { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("overview")]
    public string? Overview { get; init; }

    [JsonPropertyName("air_date")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    public DateOnly? AirDate { get; init; }

    [JsonPropertyName("episode_count")]
    public int EpisodeCount { get; init; }

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    [JsonPropertyName("vote_average")]
    public double VoteAverage { get; init; }
}
