using WatchNet.Data.Enums;
using WatchNet.Models.Dtos;
using WatchNet.Models.Dtos.Tmdb;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public interface ITmdbClient
{
    Task<TDto?> GetMediaDetailsAsync<TDto>(
        int tmdbId,
        string lang = "en-US",
        CancellationToken ct = default
    )
        where TDto : class, ITmdbMediaDto;

    Task<TmdbTvSeasonDto?> GetTvSeasonDetailsAsync(
        int seriesId,
        int seasonNumber,
        string lang = "en-US",
        CancellationToken ct = default
    );

    Task<TmdbResultsPageDto?> GetSearchResultsPage(
        string searchQuery,
        int pageNumber,
        string lang,
        CancellationToken ct = default
    );

    Task<TmdbResultsPageDto?> GetDiscoverResultsPage(
        MediaType mediaType,
        int pageNumber,
        string lang,
        Dictionary<string, string?> filters,
        CancellationToken ct = default
    );

    Task<TmdbResultsPageDto?> GetListResultPage(
        MediaType mediaType,
        string listType,
        int pageNumber,
        string lang,
        string? regionFilter,
        CancellationToken ct = default
    );

    Task<TmdbResultsPageDto?> GetTrendingResultsPage(
        MediaType mediaType,
        string timeWindow,
        int pageNumber,
        string lang,
        CancellationToken ct = default
    );

    Task<List<TmdbMediaPreviewDto>> GetUpcomingMediaAsync(
        MediaType mediaType,
        DateOnly fromDate,
        DateOnly toDate,
        string lang = "en-US",
        int maxCount = 8,
        CancellationToken ct = default
    );

    Task<List<TmdbMediaPreviewDto>> GetUpcomingLocalMediaAsync(
        MediaType mediaType,
        DateOnly fromDate,
        DateOnly toDate,
        string lang = "pl-PL",
        int maxCount = 2,
        IReadOnlySet<int>? excludeTmdbIds = null,
        CancellationToken ct = default
    );
}
