using WatchNet.Models.Dtos.Omdb;

namespace WatchNet.Shared.ApiClients.OmdbApi;

public interface IOmdbClient
{
    Task<OmdbRatingsDto?> GetRatingsAsync(string? imdbId, CancellationToken ct = default);
}
