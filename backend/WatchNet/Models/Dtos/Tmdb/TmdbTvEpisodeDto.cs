using System.Text.Json.Serialization;
using WatchNet.Models.Dtos.Tmdb;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbTvEpisodeDto
{
    [JsonPropertyName("id")]
    public int TmdbId { get; init; }

    [JsonPropertyName("show_id")]
    public int? ShowId { get; init; }

    [JsonPropertyName("external_ids")]
    public ExternalIds? ExternalIds { get; init; }

    [JsonIgnore]
    public string ImdbId => ExternalIds?.ImdbId ?? string.Empty;

    [JsonPropertyName("name")]
    public string EpisodeName { get; init; } = string.Empty;

    [JsonPropertyName("production_code")]
    public string? ProductionCode { get; init; }

    [JsonPropertyName("overview")]
    public string? Overview { get; init; }

    [JsonPropertyName("air_date")]
    public DateOnly AirDate { get; init; }

    [JsonPropertyName("episode_number")]
    public int EpisodeNumber { get; init; }

    [JsonPropertyName("season_number")]
    public int SeasonNumber { get; init; }

    [JsonPropertyName("runtime")]
    public int Runtime { get; init; }

    [JsonPropertyName("still_path")]
    public string? StillPath { get; init; }

    [JsonPropertyName("crew")]
    public List<TmdbCrewMemberDto?>? Crew { get; init; }

    [JsonPropertyName("guest_stars")]
    public List<TmdbCastMemberDto?>? GuestStars { get; init; }
}