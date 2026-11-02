using Microsoft.Extensions.Options;
using WatchNet.Models.Dtos.Omdb;

namespace WatchNet.Shared.ApiClients.OmdbApi;

public class OmdbClient(HttpClient httpClient, IOptions<OmdbClientOptions> options) : IOmdbClient
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly string _apiKey = options.Value.ApiKey;

    public async Task<OmdbRatingsDto?> GetRatingsAsync(string imdbId)
    {
        var response = await _httpClient.GetAsync($"?i={imdbId}&apikey={_apiKey}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<OmdbRatingsDto>();
    }
}
