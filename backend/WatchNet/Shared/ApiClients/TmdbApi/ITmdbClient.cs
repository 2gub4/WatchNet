using WatchNet.Models.Dtos;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Models.Media;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public interface ITmdbClient
{
    Task<TDto?> GetMediaDetailsAsync<TDto>(int tmdbId, string lang = "en-US")
        where TDto : class, ITmdbMediaDto;

    Task<TmdbResultsPageDto?> GetSearchResultsPage(string searchQuery, int pageNumber, string lang);

    Task<TmdbResultsPageDto?> GetDiscoverResultsPage(
        string mediaType,
        int pageNumber,
        string lang,
        Dictionary<string, string?> filters
    );

    Task<TmdbResultsPageDto?> GetListResultPage(
        string mediaType,
        string listType,
        int pageNumber,
        string lang,
        string? regionFilter
    );

    Task<TmdbResultsPageDto?> GetTrendingResultsPage(
        string mediaType,
        string timeWindow,
        int pageNumber,
        string lang
    );

    Task<List<TmdbMediaPreviewDto>> GetUpcomingMediaAsync(
        string mediaType,
        DateOnly fromDate,
        DateOnly toDate,
        string lang = "en-US",
        int maxCount = 8,
        CancellationToken ct = default
    );
}
