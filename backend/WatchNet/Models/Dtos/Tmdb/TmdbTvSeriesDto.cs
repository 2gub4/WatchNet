using System.Text.Json.Serialization;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbTvSeriesDto : ITmdbWatchableDto
{
    [JsonPropertyName("id")]
    public int TmdbId { get; init; }

    [JsonPropertyName("external_ids")]
    public ExternalIds ExternalIds { get; init; } = new();

    [JsonIgnore]
    public string ImdbId => ExternalIds?.ImdbId ?? string.Empty;

    [JsonPropertyName("name")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("original_name")]
    public string OriginalTitle { get; init; } = string.Empty;

    [JsonPropertyName("poster_path")]
    public string PosterPath { get; init; } = string.Empty;

    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; init; }

    [JsonPropertyName("first_air_date")]
    public DateOnly ReleaseDate { get; init; }

    [JsonPropertyName("last_air_date")]
    public string? LastAirDate { get; init; }

    [JsonPropertyName("number_of_episodes")]
    public int NumberOfEpisodes { get; init; }

    [JsonPropertyName("number_of_seasons")]
    public int NumberOfSeasons { get; init; }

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
    public List<TmdbProductionCompanyDto>? ProductionCompanies { get; set; }

    [JsonIgnore]
    public TmdbProductionCompanyDto? ProductionCompany => ProductionCompanies?.FirstOrDefault();

    //W przypadku serialu credits odnosi się do ostatniego sezonu
    [JsonPropertyName("credits")]
    public TmdbCreditsDto? Credits { get; init; }

    //W przypadku serialu aggregate_credits odnosi się do wszystkich sezonów
    [JsonPropertyName("aggregate_credits")]
    public TmdbAggregateCreditsDto? AggregateCredits { get; init; } = new();

    [JsonPropertyName("genres")]
    public List<TmdbGenreDto> Genres { get; init; } = [];

    [JsonPropertyName("watch/providers")]
    public TmdbWatchProvidersResponseDto? WatchProvidersResponse { get; init; }

    [JsonIgnore]
    public TmdbCountryProvidersDto? WatchProviders => WatchProvidersResponse?.PolandProviders;

    [JsonPropertyName("last_episode_to_air")]
    public TmdbTvEpisodeDto? LastEpisodeToAir { get; init; }

    [JsonPropertyName("networks")]
    public List<TmdbNetworkDto?> Networks { get; init; } = [];

    [JsonIgnore]
    public TmdbNetworkDto? Network => Networks?.FirstOrDefault();

    public static string MediaType => "tv";
    public static string AppendToResponseOptions => "external_ids,credits,aggregate_credits,watch/providers";
}
