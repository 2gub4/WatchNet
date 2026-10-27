using Microsoft.Extensions.Options;

namespace WatchNet.Shared.ApiClients.OmdbApi;

public class OmdbApiClient(HttpClient httpClient, IOptions<OmdbClientOptions> options) : IMoviesApiClient<string>
{
    private readonly HttpClient _httpClient = httpClient;

    private readonly string _apiKey = options.Value.ApiKey;

    public async Task<string> GetMediaDetailsAsync(string id)
    {
        var response = await _httpClient.GetAsync($"?i={id}&apikey={_apiKey}");
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        return "error";
    }
}
