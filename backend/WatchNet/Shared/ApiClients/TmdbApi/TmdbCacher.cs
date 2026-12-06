using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Hybrid;
using WatchNet.Data.Enums;
using WatchNet.Models.Dtos;
using WatchNet.Models.Dtos.Tmdb;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public sealed class TmdbCacher(ITmdbClient tmdbClient, HybridCache hybridCache) : ITmdbClient
{
    private readonly ITmdbClient _tmdbClient = tmdbClient;
    private readonly HybridCache _hybridCache = hybridCache;

    private static readonly HybridCacheEntryOptions DetailsCacheOptions = new()
    {
        Expiration = TimeSpan.FromHours(2),
        LocalCacheExpiration = TimeSpan.FromHours(1),
    };

    private static readonly HybridCacheEntryOptions ListsCacheOptions = new()
    {
        Expiration = TimeSpan.FromMinutes(15),
        LocalCacheExpiration = TimeSpan.FromMinutes(10),
    };

    private static readonly HybridCacheEntryOptions SearchCacheOptions = new()
    {
        Expiration = TimeSpan.FromMinutes(5),
        LocalCacheExpiration = TimeSpan.FromMinutes(5),
    };

    private static readonly HybridCacheEntryOptions UpcomingCacheOptions = new()
    {
        Expiration = TimeSpan.FromHours(1),
        LocalCacheExpiration = TimeSpan.FromMinutes(30),
    };

    public async Task<TDto?> GetMediaDetailsAsync<TDto>(
        int tmdbId,
        string lang = "en-US",
        CancellationToken ct = default
    )
        where TDto : class, ITmdbMediaDto
    {
        var cacheKey = $"tmdb:details:{TDto.MediaTypeString}:{tmdbId}:{NormalizeLang(lang)}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async innerCt => await _tmdbClient.GetMediaDetailsAsync<TDto>(tmdbId, lang, innerCt),
            options: DetailsCacheOptions,
            cancellationToken: ct
        );
    }

    public async Task<TmdbTvSeasonDto?> GetTvSeasonDetailsAsync(
        int seriesId,
        int seasonNumber,
        string lang = "en-US",
        CancellationToken ct = default
    )
    {
        var cacheKey = $"tmdb:tv:{seriesId}:season:{seasonNumber}:{NormalizeLang(lang)}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async innerCt =>
                await _tmdbClient.GetTvSeasonDetailsAsync(seriesId, seasonNumber, lang, innerCt),
            options: DetailsCacheOptions,
            cancellationToken: ct
        );
    }

    public async Task<TmdbResultsPageDto?> GetSearchResultsPage(
        string searchQuery,
        int pageNumber,
        string lang,
        CancellationToken ct = default
    )
    {
        var normalizedQuery = ToCompactKeySegment(searchQuery.Trim().ToLowerInvariant());
        var cacheKey = $"tmdb:search:multi:{normalizedQuery}:p{pageNumber}:{NormalizeLang(lang)}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async innerCt =>
                await _tmdbClient.GetSearchResultsPage(searchQuery, pageNumber, lang, innerCt),
            options: SearchCacheOptions,
            cancellationToken: ct
        );
    }

    public async Task<TmdbResultsPageDto?> GetDiscoverResultsPage(
        MediaType mediaType,
        int pageNumber,
        string lang,
        Dictionary<string, string?> filters,
        CancellationToken ct = default
    )
    {
        var filtersSegment = BuildFiltersSegment(filters);
        var cacheKey =
            $"tmdb:discover:{mediaType.ToTmdbPath()}:p{pageNumber}:{NormalizeLang(lang)}:{filtersSegment}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async innerCt =>
                await _tmdbClient.GetDiscoverResultsPage(
                    mediaType,
                    pageNumber,
                    lang,
                    filters,
                    innerCt
                ),
            options: ListsCacheOptions,
            cancellationToken: ct
        );
    }

    public async Task<TmdbResultsPageDto?> GetListResultPage(
        MediaType mediaType,
        string listType,
        int pageNumber,
        string lang,
        string? regionFilter,
        CancellationToken ct = default
    )
    {
        var region = string.IsNullOrWhiteSpace(regionFilter)
            ? "all"
            : regionFilter.Trim().ToUpperInvariant();
        var cacheKey =
            $"tmdb:list:{mediaType.ToTmdbPath()}:{listType.ToLowerInvariant()}:p{pageNumber}:{NormalizeLang(lang)}:{region}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async innerCt =>
                await _tmdbClient.GetListResultPage(
                    mediaType,
                    listType,
                    pageNumber,
                    lang,
                    regionFilter,
                    innerCt
                ),
            options: ListsCacheOptions,
            cancellationToken: ct
        );
    }

    public async Task<TmdbResultsPageDto?> GetTrendingResultsPage(
        MediaType mediaType,
        string timeWindow,
        int pageNumber,
        string lang,
        CancellationToken ct = default
    )
    {
        var cacheKey =
            $"tmdb:trending:{mediaType.ToTmdbPath()}:{timeWindow.ToLowerInvariant()}:p{pageNumber}:{NormalizeLang(lang)}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async innerCt =>
                await _tmdbClient.GetTrendingResultsPage(
                    mediaType,
                    timeWindow,
                    pageNumber,
                    lang,
                    innerCt
                ),
            options: ListsCacheOptions,
            cancellationToken: ct
        );
    }

    public async Task<List<TmdbMediaPreviewDto>> GetUpcomingMediaAsync(
        MediaType mediaType,
        DateOnly fromDate,
        DateOnly toDate,
        string lang = "en-US",
        int maxCount = 8,
        CancellationToken ct = default
    )
    {
        var cacheKey =
            $"tmdb:upcoming:{mediaType.ToTmdbPath()}:{fromDate:yyyy-MM-dd}:{toDate:yyyy-MM-dd}:{NormalizeLang(lang)}:max{maxCount}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async innerCt =>
                await _tmdbClient.GetUpcomingMediaAsync(
                    mediaType,
                    fromDate,
                    toDate,
                    lang,
                    maxCount,
                    innerCt
                ),
            options: UpcomingCacheOptions,
            cancellationToken: ct
        );
    }

    public async Task<List<TmdbMediaPreviewDto>> GetUpcomingLocalMediaAsync(
        MediaType mediaType,
        DateOnly fromDate,
        DateOnly toDate,
        string lang = "pl-PL",
        int maxCount = 2,
        IReadOnlySet<int>? excludeTmdbIds = null,
        CancellationToken ct = default
    )
    {
        var excludedSegment =
            excludeTmdbIds is { Count: > 0 }
                ? ToCompactKeySegment(string.Join(",", excludeTmdbIds.Order()))
                : "none";

        var cacheKey =
            $"tmdb:upcoming-local:{mediaType.ToTmdbPath()}:{fromDate:yyyy-MM-dd}:{toDate:yyyy-MM-dd}:{NormalizeLang(lang)}:max{maxCount}:ex-{excludedSegment}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async innerCt =>
                await _tmdbClient.GetUpcomingLocalMediaAsync(
                    mediaType,
                    fromDate,
                    toDate,
                    lang,
                    maxCount,
                    excludeTmdbIds,
                    innerCt
                ),
            options: UpcomingCacheOptions,
            cancellationToken: ct
        );
    }

    private static string NormalizeLang(string lang) =>
        string.IsNullOrWhiteSpace(lang) ? "en-us" : lang.Trim().ToLowerInvariant();

    private static string BuildFiltersSegment(Dictionary<string, string?> filters)
    {
        if (filters.Count == 0)
            return "none";

        var canonical = string.Join(
            "&",
            filters
                .OrderBy(kvp => kvp.Key, StringComparer.Ordinal)
                .Select(kvp => $"{kvp.Key}={kvp.Value ?? string.Empty}")
        );

        return ToCompactKeySegment(canonical);
    }

    private static string ToCompactKeySegment(string raw)
    {
        if (raw.Length <= 64 && !raw.Contains(':'))
            return Uri.EscapeDataString(raw);

        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexStringLower(hashBytes)[..24];
    }
}
