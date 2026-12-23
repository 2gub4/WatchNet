using System.Text.Json.Serialization;
using WatchNet.Models.Dtos.Tmdb.Converters;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbTvEpisodeDto
{
    [JsonPropertyName("id")]
    public int TmdbId { get; init; }

    [JsonPropertyName("season_number")]
    public int SeasonNumber { get; init; }

    [JsonPropertyName("episode_number")]
    public int EpisodeNumber { get; init; }

    [JsonPropertyName("name")]
    public string EpisodeName { get; init; } = string.Empty;

    [JsonPropertyName("air_date")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    public DateOnly? AirDate { get; init; }

    [JsonPropertyName("runtime")]
    public int? Runtime { get; init; }

    [JsonPropertyName("overview")]
    public string? Overview { get; init; }

    [JsonPropertyName("still_path")]
    public string? StillPath { get; init; }

    [JsonPropertyName("vote_average")]
    public double VoteAverage { get; init; }

    [JsonPropertyName("vote_count")]
    public int VoteCount { get; init; }

    [JsonPropertyName("guest_stars")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<TmdbCastMemberDto>? GuestStars { get; init; }
}
