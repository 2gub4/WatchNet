using WatchNet.Models.Dtos.Tmdb;

namespace WatchNet.Models.Dtos;

public interface ITmdbMediaDto
{
    int TmdbId { get; }
    string? ImdbId { get; }
    string? Title { get; }
    string? OriginalTitle { get; }
    string? PosterPath { get; }
    string? BackdropPath { get; }
    DateOnly ReleaseDate { get; }
    string? Overview { get; }
    string? OriginalLanguage { get; }
    string? Homepage { get; }
    List<string?> OriginCountries { get; }

    List<TmdbGenreDto> Genres { get; }
    TmdbCreditsDto? Credits { get; }
    TmdbProductionCompanyDto? ProductionCompany { get; }
    TmdbCountryProvidersDto? WatchProviders { get; }


    static abstract string MediaType { get; }
    static abstract string AppendToResponseOptions { get; }
}
