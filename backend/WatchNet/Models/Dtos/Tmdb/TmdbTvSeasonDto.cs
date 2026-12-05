using System.Text.Json.Serialization;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbTvSeasonDto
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
    public DateOnly? AirDate { get; init; }

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    [JsonPropertyName("vote_average")]
    public double VoteAverage { get; init; }

    [JsonPropertyName("episodes")]
    public List<TmdbTvEpisodeDto> Episodes { get; init; } = [];

    [JsonPropertyName("credits")]
    public TmdbCreditsDto? Credits { get; init; }
}
