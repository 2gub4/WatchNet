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

    public async Task<TDto?> GetMediaDetailsAsync<TDto>(int tmdbId, string lang = "en-US")
        where TDto : class, ITmdbMediaDto
    {
        var cacheKey = $"tmdb:details:{TDto.MediaTypeString}:{tmdbId}:{NormalizeLang(lang)}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async _ => await _tmdbClient.GetMediaDetailsAsync<TDto>(tmdbId, lang),
            options: DetailsCacheOptions
        );
    }

    public async Task<TmdbTvSeasonDto?> GetTvSeasonDetailsAsync(
        int seriesId,
        int seasonNumber,
        string lang = "en-US"
    )
    {
        var cacheKey = $"tmdb:tv:{seriesId}:season:{seasonNumber}:{NormalizeLang(lang)}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async _ => await _tmdbClient.GetTvSeasonDetailsAsync(seriesId, seasonNumber, lang),
            options: DetailsCacheOptions
        );
    }

    public async Task<TmdbResultsPageDto?> GetSearchResultsPage(
        string searchQuery,
        int pageNumber,
        string lang
    )
    {
        var normalizedQuery = ToCompactKeySegment(searchQuery.Trim().ToLowerInvariant());
        var cacheKey = $"tmdb:search:multi:{normalizedQuery}:p{pageNumber}:{NormalizeLang(lang)}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async _ => await _tmdbClient.GetSearchResultsPage(searchQuery, pageNumber, lang),
            options: SearchCacheOptions
        );
    }

    public async Task<TmdbResultsPageDto?> GetDiscoverResultsPage(
        MediaType mediaType,
        int pageNumber,
        string lang,
        Dictionary<string, string?> filters
    )
    {
        var filtersSegment = BuildFiltersSegment(filters);
        var cacheKey =
            $"tmdb:discover:{mediaType.ToTmdbPath()}:p{pageNumber}:{NormalizeLang(lang)}:{filtersSegment}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async _ =>
                await _tmdbClient.GetDiscoverResultsPage(mediaType, pageNumber, lang, filters),
            options: ListsCacheOptions
        );
    }

    public async Task<TmdbResultsPageDto?> GetListResultPage(
        MediaType mediaType,
        string listType,
        int pageNumber,
        string lang,
        string? regionFilter
    )
    {
        var region = string.IsNullOrWhiteSpace(regionFilter)
            ? "all"
            : regionFilter.Trim().ToUpperInvariant();
        var cacheKey =
            $"tmdb:list:{mediaType.ToTmdbPath()}:{listType.ToLowerInvariant()}:p{pageNumber}:{NormalizeLang(lang)}:{region}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async _ =>
                await _tmdbClient.GetListResultPage(
                    mediaType,
                    listType,
                    pageNumber,
                    lang,
                    regionFilter
                ),
            options: ListsCacheOptions
        );
    }

    public async Task<TmdbResultsPageDto?> GetTrendingResultsPage(
        MediaType mediaType,
        string timeWindow,
        int pageNumber,
        string lang
    )
    {
        var cacheKey =
            $"tmdb:trending:{mediaType.ToTmdbPath()}:{timeWindow.ToLowerInvariant()}:p{pageNumber}:{NormalizeLang(lang)}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async _ =>
                await _tmdbClient.GetTrendingResultsPage(mediaType, timeWindow, pageNumber, lang),
            options: ListsCacheOptions
        );
    }

    public async Task<List<TmdbMediaPreviewDto>> GetUpcomingMediaAsync(
        MediaType mediaType,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken ct,
        string lang = "en-US",
        int maxCount = 8
    )
    {
        var cacheKey =
            $"tmdb:upcoming:{mediaType.ToTmdbPath()}:{fromDate:yyyy-MM-dd}:{toDate:yyyy-MM-dd}:{NormalizeLang(lang)}:max{maxCount}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async cancel =>
                await _tmdbClient.GetUpcomingMediaAsync(
                    mediaType,
                    fromDate,
                    toDate,
                    cancel,
                    lang,
                    maxCount
                ),
            options: UpcomingCacheOptions,
            cancellationToken: ct
        );
    }

    public async Task<List<TmdbMediaPreviewDto>> GetUpcomingLocalMediaAsync(
        MediaType mediaType,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken ct,
        string lang = "pl-PL",
        int maxCount = 2,
        IReadOnlySet<int>? excludeTmdbIds = null
    )
    {
        var excludedSegment = excludeTmdbIds is { Count: > 0 }
            ? ToCompactKeySegment(string.Join(",", excludeTmdbIds.Order()))
            : "none";

        var cacheKey =
            $"tmdb:upcoming-local:{mediaType.ToTmdbPath()}:{fromDate:yyyy-MM-dd}:{toDate:yyyy-MM-dd}:{NormalizeLang(lang)}:max{maxCount}:ex-{excludedSegment}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async cancel =>
                await _tmdbClient.GetUpcomingLocalMediaAsync(
                    mediaType,
                    fromDate,
                    toDate,
                    cancel,
                    lang,
                    maxCount,
                    excludeTmdbIds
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
