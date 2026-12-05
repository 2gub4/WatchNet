using System.Text.Json.Serialization;
using WatchNet.Models.Dtos.Tmdb.Converters;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbTvSeriesDto : ITmdbWatchableDto
{
    public const int MaxSeasons = 25;
    public const int MaxProductionCompanies = 15;

    private string? _imdbId;
    private TmdbCountryProvidersDto? _watchProviders;
    private List<TmdbTvSeasonSummaryDto> _seasons = [];
    private List<TmdbProductionCompanyDto>? _productionCompanies;

    [JsonPropertyName("id")]
    public int TmdbId { get; init; }

    [JsonPropertyName("external_ids")]
    public ExternalIds? ExternalIds
    {
        init => _imdbId = string.IsNullOrWhiteSpace(value?.ImdbId) ? null : value.ImdbId.Trim();
    }

    public string? ImdbId
    {
        get => _imdbId;
        init => _imdbId = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    [JsonPropertyName("name")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("original_name")]
    public string OriginalTitle { get; init; } = string.Empty;

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; init; }

    [JsonPropertyName("first_air_date")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    public DateOnly? ReleaseDate { get; init; }

    [JsonPropertyName("last_air_date")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    public DateOnly? LastAirDate { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonPropertyName("vote_average")]
    public double VoteAverage { get; init; }

    [JsonPropertyName("number_of_episodes")]
    public int NumberOfEpisodes { get; init; }

    [JsonPropertyName("number_of_seasons")]
    public int NumberOfSeasons { get; init; }

    [JsonPropertyName("seasons")]
    public List<TmdbTvSeasonSummaryDto> Seasons
    {
        get => _seasons;
        init =>
            _seasons = (value ?? [])
                .OrderBy(s => s.SeasonNumber)
                .Take(MaxSeasons)
                .ToList();
    }

    [JsonPropertyName("overview")]
    public string? Overview { get; init; }

    [JsonPropertyName("original_language")]
    public string? OriginalLanguage { get; init; }

    [JsonPropertyName("homepage")]
    public string? Homepage { get; init; }

    [JsonPropertyName("created_by")]
    public List<TmdbCreatedByDto?> CreatedBy { get; init; } = [];

    [JsonPropertyName("origin_country")]
    public List<string?> OriginCountries { get; init; } = [];

    [JsonPropertyName("production_companies")]
    public List<TmdbProductionCompanyDto>? ProductionCompanies
    {
        get => _productionCompanies;
        init => _productionCompanies = value?.Take(MaxProductionCompanies).ToList();
    }

    [JsonPropertyName("aggregate_credits")]
    public TmdbCreditsDto? Credits { get; init; }

    [JsonPropertyName("genres")]
    public List<TmdbGenreDto> Genres { get; init; } = [];

    [JsonPropertyName("watch/providers")]
    public TmdbWatchProvidersResponseDto? WatchProvidersResponse
    {
        init => _watchProviders = value?.PolandProviders;
    }

    public TmdbCountryProvidersDto? WatchProviders
    {
        get => _watchProviders;
        init => _watchProviders = value;
    }

    [JsonPropertyName("last_episode_to_air")]
    public TmdbTvEpisodeDto? LastEpisodeToAir { get; init; }

    [JsonPropertyName("next_episode_to_air")]
    public TmdbTvEpisodeDto? NextEpisodeToAir { get; init; }

    [JsonPropertyName("networks")]
    public List<TmdbNetworkDto?> Networks { get; init; } = [];

    public static string MediaTypeString => "tv";

    public static string AppendToResponseOptions =>
        "external_ids,aggregate_credits,watch/providers";
}
