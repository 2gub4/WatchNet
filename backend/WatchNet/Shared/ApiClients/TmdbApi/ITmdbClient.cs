using WatchNet.Models.Dtos;
using WatchNet.Models.Dtos.Tmdb;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public interface ITmdbClient
{
    Task<TDto?> GetMediaDetailsAsync<TDto>(int tmdbId, string lang = "en-US") where TDto : class, ITmdbMediaDto;

    Task<TmdbResultsPageDto?> GetSearchResultsPage(string searchQuery, int pageNumber, string lang);

    Task<TmdbResultsPageDto?> GetDiscoverResultsPage(string mediaType, int pageNumber, string lang, Dictionary<string, string?> filters);
}
