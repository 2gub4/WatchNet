using System.Text.Json.Serialization;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbReleaseDatesResponseDto
{
    [JsonPropertyName("id")]
    public int? ProductionId { get; init; }

    [JsonPropertyName("results")]
    public List<TmdbReleaseDateDto> Results { get; init; } = [];
}

public record TmdbReleaseDateDto
{
    [JsonPropertyName("iso_3166_1")]
    public string CountryCode { get; init; } = string.Empty;

    [JsonPropertyName("release_dates")]
    public List<TmdbReleaseDateDetailsDto> ReleaseDates { get; init; } = [];
}

public record TmdbReleaseDateDetailsDto
{
    [JsonPropertyName("certification")]
    public string? AgeRestriction { get; init; }

    [JsonPropertyName("release_date")]
    public DateTime ReleaseDate { get; init; }

    [JsonPropertyName("type")]
    public ReleaseType Type { get; init; }
}
