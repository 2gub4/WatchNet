using WatchNet.Models.Dtos;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Shared.Utilities;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public class TmdbClient(HttpClient httpClient) : ITmdbClient
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<TDto?> GetMediaDetailsAsync<TDto>(int tmdbId, string lang) where TDto : class, ITmdbMediaDto
    {

        var response = await _httpClient.GetAsync($"{TDto.MediaType}/{tmdbId}?append_to_response={TDto.AppendToResponseOptions}&language={lang}");

        if (!response.IsSuccessStatusCode) return null;
       
        return await response.Content.ReadFromJsonAsync<TDto>();
    }

    public async Task<TmdbSearchResultsPageDto?> GetSearchResultsPage(string searchQuery, int pageNumber, string lang)
    {
        var response = await _httpClient.GetAsync($"search/multi?query={Uri.EscapeDataString(searchQuery)}&include_adult=false&language={lang}&page={pageNumber}");

        if (!response.IsSuccessStatusCode) return null;

        var result = await response.Content.ReadFromJsonAsync<TmdbSearchResultsPageDto>();

        if (result is not null)
        {
            if (result.TotalPages > 0 && pageNumber > result.TotalPages)
            {
                return new TmdbSearchResultsPageDto
                {
                    PageNumber = pageNumber,
                    TotalPages = result.TotalPages,
                    TotalResults = result.TotalResults
                };

            }
        }

        return result;
    }
}
