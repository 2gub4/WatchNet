using Microsoft.Extensions.Caching.Hybrid;
using WatchNet.Models.Dtos.Omdb;

namespace WatchNet.Shared.ApiClients.OmdbApi;

public sealed class OmdbCacher(
    IOmdbClient omdbClient,
    HybridCache hybridCache,
    ILogger<OmdbCacher> logger
) : IOmdbClient
{
    private readonly IOmdbClient _omdbClient = omdbClient;

    private readonly HybridCache _hybridCache = hybridCache;

    private readonly ILogger<OmdbCacher> _logger = logger;

    private static readonly HybridCacheEntryOptions OmdbRatingCacheOptions = new()
    {
        Expiration = TimeSpan.FromHours(6),
        LocalCacheExpiration = TimeSpan.FromHours(6),
    };

    public async Task<OmdbRatingsDto?> GetRatingsAsync(
        string? imdbId,
        CancellationToken ct = default
    )
    {
        if (string.IsNullOrWhiteSpace(imdbId))
            return null;

        var cacheKey = $"omdb:ratings:{imdbId.Trim().ToLowerInvariant()}";

        try
        {
            return await _hybridCache.GetOrCreateAsync(
                cacheKey,
                async innerCt => await _omdbClient.GetRatingsAsync(imdbId, innerCt),
                options: OmdbRatingCacheOptions,
                cancellationToken: ct
            );
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            _logger.LogWarning(
                ex,
                "Failed to fetch OMDb ratings for IMDb ID {ImdbId}.",
                imdbId
            );
            return null;
        }
    }
}
