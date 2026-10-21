namespace WatchNet.Shared.TmdbApi;

public class TmdbApiClient(HttpClient httpClient)
{
    private readonly HttpClient _httpClient = httpClient;
}
