namespace WatchNet.Shared.ApiClients.TmdbApi;

public class TmdbApiClient(HttpClient httpClient) : IMoviesApiClient<int>
{
    private readonly HttpClient _httpClient = httpClient;
    public async Task<string> GetMediaDetailsAsync(int id) 
    {
        var response = await _httpClient.GetAsync($"movie/{id}");
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        return "error";
    }
}
