using WatchNet.Data.Enums;
using WatchNet.Models.Dtos;
using WatchNet.Models.Dtos.Tmdb;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public interface ITmdbClient
{
    Task<TDto?> GetMediaDetailsAsync<TDto>(int tmdbId, string lang = "en-US")
        where TDto : class, ITmdbMediaDto;

    Task<TmdbResultsPageDto?> GetSearchResultsPage(string searchQuery, int pageNumber, string lang);

    Task<TmdbResultsPageDto?> GetDiscoverResultsPage(
        MediaType mediaType,
        int pageNumber,
        string lang,
        Dictionary<string, string?> filters
    );

    Task<TmdbResultsPageDto?> GetListResultPage(
        MediaType mediaType,
        string listType,
        int pageNumber,
        string lang,
        string? regionFilter
    );

    Task<TmdbResultsPageDto?> GetTrendingResultsPage(
        MediaType mediaType,
        string timeWindow,
        int pageNumber,
        string lang
    );

    Task<List<TmdbMediaPreviewDto>> GetUpcomingMediaAsync(
        MediaType mediaType,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken ct,
        string lang = "en-US",
        int maxCount = 8
    );

    Task<List<TmdbMediaPreviewDto>> GetUpcomingLocalMediaAsync(
        MediaType mediaType,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken ct,
        string lang = "pl-PL",
        int maxCount = 2,
        IReadOnlySet<int>? excludeTmdbIds = null
    );

    Task<TmdbTvSeasonDto?> GetTvSeasonDetailsAsync(
        int seriesId,
        int seasonNumber,
        string lang = "en-US",
        CancellationToken ct = default
    );
}
