using System.Text.Json.Serialization;
using WatchNet.Models.Dtos.Tmdb.Converters;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbTvSeasonDto
{
    public const int MaxEpisodes = 25;

    private List<TmdbTvEpisodeDto> _episodes = [];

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

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    [JsonPropertyName("vote_average")]
    public double VoteAverage { get; init; }

    [JsonPropertyName("episodes")]
    public List<TmdbTvEpisodeDto> Episodes
    {
        get => _episodes;
        init =>
            _episodes = (value ?? [])
                .OrderBy(e => e.EpisodeNumber)
                .Take(MaxEpisodes)
                .ToList();
    }

    [JsonPropertyName("credits")]
    public TmdbCreditsDto? Credits { get; init; }
}
