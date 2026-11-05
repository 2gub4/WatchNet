using WatchNet.Models.Dtos;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public interface ITmdbClient
{
    Task<TDto?> GetMediaDetailsAsync<TDto>(int tmdbId, string lang="en-US") where TDto : class, ITmdbMediaDto;
}

