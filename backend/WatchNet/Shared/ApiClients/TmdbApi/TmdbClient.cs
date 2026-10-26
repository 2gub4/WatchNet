using WatchNet.Utilities;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public class TmdbApiClient(HttpClient httpClient) : IMoviesApiClient<int>
{
    private readonly HttpClient _httpClient = httpClient;
    public async Task<string> GetMediaDetailsAsync(int id) 
    {
        var response = await _httpClient.GetAsync($"movie/{id}");
        if (response.IsSuccessStatusCode)
        {
            var content = Convert.ToString(await response.Content.ReadFromJsonAsync<object>()) ?? "tmdb error";
            return content;
        }
        return "error";
    }
}
