using Microsoft.Extensions.Caching.Hybrid;
using WatchNet.Models.Dtos.Omdb;

namespace WatchNet.Shared.ApiClients.OmdbApi;

public sealed class OmdbCacher(IOmdbClient omdbClient, HybridCache hybridCache) : IOmdbClient
{
    private readonly IOmdbClient _omdbClient = omdbClient;

    private readonly HybridCache _hybridCache = hybridCache;

    private static readonly HybridCacheEntryOptions OmdbRatingCacheOptions = new()
    {
        Expiration = TimeSpan.FromHours(6),
        LocalCacheExpiration = TimeSpan.FromHours(12),
    };

    public async Task<OmdbRatingsDto?> GetRatingsAsync(
        string? imdbId,
        CancellationToken ct = default
    )
    {
        if (string.IsNullOrWhiteSpace(imdbId))
            return null;

        var cacheKey = $"omdb:ratings:{imdbId.Trim().ToLowerInvariant()}";

        return await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async innerCt => await _omdbClient.GetRatingsAsync(imdbId, innerCt),
            options: OmdbRatingCacheOptions,
            cancellationToken: ct
        );
    }
}
