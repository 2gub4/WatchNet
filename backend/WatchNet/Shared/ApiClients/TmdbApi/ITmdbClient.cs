using WatchNet.Models.Dtos;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public interface ITmdbClient
{
    Task<TDto?> GetMediaDetailsAsync<TDto>(int tmdbId) where TDto : class, ITmdbMediaDto;
}

