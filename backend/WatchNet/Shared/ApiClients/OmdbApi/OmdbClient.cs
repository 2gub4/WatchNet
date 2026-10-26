namespace WatchNet.Shared.ApiClients.OmdbApi;

public class OmdbApiClient(HttpClient httpClient) : IMoviesApiClient<string>
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<string> GetMediaDetailsAsync(string id)
    {
        var response = await _httpClient.GetAsync(id);
        if (response.IsSuccessStatusCode)
        {
            var content = Convert.ToString(await response.Content.ReadFromJsonAsync<object>()) ?? "omdb error";
            return content;
        }
        return "error";
    }
}
