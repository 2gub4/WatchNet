using System.Net;
using Microsoft.Extensions.Options;
using WatchNet.Models.Dtos.Omdb;

namespace WatchNet.Shared.ApiClients.OmdbApi;

public class OmdbClient(HttpClient httpClient, IOptions<OmdbClientOptions> options) : IOmdbClient
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly string _apiKey = options.Value.ApiKey;

    public async Task<OmdbRatingsDto?> GetRatingsAsync(string imdbId)
    {
        if (string.IsNullOrWhiteSpace(imdbId))
            return null;

        var response = await _httpClient.GetAsync(
            $"?i={Uri.EscapeDataString(imdbId)}&apikey={_apiKey}"
        );

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<OmdbRatingsDto>();
    }
}
