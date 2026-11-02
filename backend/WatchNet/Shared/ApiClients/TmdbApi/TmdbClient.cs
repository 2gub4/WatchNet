using WatchNet.Models.Dtos;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public class TmdbClient(HttpClient httpClient) : ITmdbClient
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<TDto?> GetMediaDetailsAsync<TDto>(int tmdbId) where TDto : class, ITmdbMediaDto
    {
        var response = await _httpClient.GetAsync($"{TDto.MediaType}/{tmdbId}?append_to_response=external_ids,credits,providers");

        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadFromJsonAsync<TDto>();
    }
}
