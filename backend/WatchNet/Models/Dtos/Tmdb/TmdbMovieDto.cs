using System.Text.Json.Serialization;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbMovieDto : ITmdbWatchableDto
{
    [JsonPropertyName("id")]
    public int TmdbId { get; init; }

    [JsonPropertyName("imdb_id")]
    public string ImdbId { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("original_title")]
    public string OriginalTitle { get; init; } = string.Empty;

    [JsonPropertyName("release_date")]
    public DateOnly ReleaseDate { get; init; }

    [JsonPropertyName("release_dates")]
    public TmdbReleaseDatesResponseDto? ReleaseDatesResponse { get; init; }

    [JsonIgnore]
    public DateOnly? PolishReleaseDate
    {
        get
        {
            var plReleases = ReleaseDatesResponse?.Results
                .FirstOrDefault(r => r.CountryCode == "PL")?.ReleaseDates;
            if (plReleases is null || plReleases.Count == 0) return null;
            var validReleases = plReleases.Where(rd => rd.ReleaseDate != default);
            var theatricalRelease = validReleases
                .Where(rd => rd.Type is ReleaseType.Theatrical or ReleaseType.LimitedTheatrical)
                .MinBy(rd => rd.ReleaseDate);
            if (theatricalRelease is not null) return DateOnly.FromDateTime(theatricalRelease.ReleaseDate);
            var festivalRelease = validReleases
                .Where(rd => rd.Type is ReleaseType.Premiere)
                .MinBy(rd => rd.ReleaseDate);
            if (festivalRelease is null) return null;
            return DateOnly.FromDateTime(festivalRelease.ReleaseDate);
        }
    }

    [JsonPropertyName("poster_path")]
    public string PosterPath { get; init; } = string.Empty;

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
    public List<TmdbProductionCompanyDto>? ProductionCompanies { get; set; }

    [JsonIgnore]
    public TmdbProductionCompanyDto? ProductionCompany => ProductionCompanies?.FirstOrDefault();

    [JsonPropertyName("credits")]
    public TmdbCreditsDto? Credits { get; init; }
    
    [JsonPropertyName("genres")]
    public List<TmdbGenreDto> Genres { get; init; } = [];

    [JsonPropertyName("watch/providers")]
    public TmdbWatchProvidersResponseDto? WatchProvidersResponse { get; init; }

    [JsonIgnore]
    public TmdbCountryProvidersDto? WatchProviders => WatchProvidersResponse?.PolandProviders;

    public static string MediaType => "movie";
    public static string AppendToResponseOptions => "release_dates,external_ids,credits,watch/providers";
}
