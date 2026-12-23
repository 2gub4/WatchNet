using System.Text.Json.Serialization;
using WatchNet.Models.Dtos.Tmdb.Converters;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbMovieDto : ITmdbWatchableDto
{
    private string? _imdbId;
    private DateOnly? _polishReleaseDate;
    private TmdbCountryProvidersDto? _watchProviders;

    [JsonPropertyName("id")]
    public int TmdbId { get; init; }

    [JsonPropertyName("imdb_id")]
    public string? ImdbId
    {
        get => _imdbId;
        init => _imdbId = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("original_title")]
    public string OriginalTitle { get; init; } = string.Empty;

    [JsonPropertyName("tagline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tagline { get; init; }

    [JsonPropertyName("release_date")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    public DateOnly? ReleaseDate { get; init; }

    [JsonPropertyName("release_dates")]
    public TmdbReleaseDatesResponseDto? ReleaseDatesResponse
    {
        init => _polishReleaseDate = value?.ExtractPolishReleaseDate();
    }

    public DateOnly? PolishReleaseDate
    {
        get => _polishReleaseDate;
        init => _polishReleaseDate = value;
    }

    [JsonPropertyName("runtime")]
    public int? Runtime { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonPropertyName("vote_average")]
    public double VoteAverage { get; init; }

    [JsonPropertyName("vote_count")]
    public int VoteCount { get; init; }

    [JsonPropertyName("popularity")]
    public double Popularity { get; init; }

    [JsonPropertyName("budget")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public long Budget { get; init; }

    [JsonPropertyName("revenue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public long Revenue { get; init; }

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; init; }

    [JsonPropertyName("overview")]
    public string? Overview { get; init; }

    [JsonPropertyName("original_language")]
    public string? OriginalLanguage { get; init; }

    [JsonPropertyName("homepage")]
    public string? Homepage { get; init; }

    [JsonPropertyName("origin_country")]
    public List<string?> OriginCountries { get; init; } = [];

    [JsonPropertyName("production_companies")]
    public List<TmdbProductionCompanyDto>? ProductionCompanies { get; init; }

    [JsonPropertyName("credits")]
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

    public static string MediaTypeString => "movie";

    public static string AppendToResponseOptions => "release_dates,credits,watch/providers";
}
