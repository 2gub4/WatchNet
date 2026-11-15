using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Dtos;

public interface ITmdbWatchableDto : ITmdbMediaDto
{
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
    List<TmdbProductionCompanyDto>? ProductionCompanies { get; }
    TmdbCountryProvidersDto? WatchProviders { get; }
}
