using Microsoft.AspNetCore.WebUtilities;
using WatchNet.Models.Dtos;
using WatchNet.Models.Dtos.Tmdb;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public class TmdbClient(HttpClient httpClient) : ITmdbClient
{
    private readonly HttpClient _httpClient = httpClient;

    private readonly Dictionary<string, string?> _basicDiscoverFilters = new()
    {
        ["adult"] = "false",
        ["vote_count.gte"] = "200",
        ["sort_by"] = "popularity.desc",
    };

    public async Task<TDto?> GetMediaDetailsAsync<TDto>(int tmdbId, string lang) where TDto : class, ITmdbMediaDto
    {

        var response = await _httpClient.GetAsync($"{TDto.MediaType}/{tmdbId}?append_to_response={TDto.AppendToResponseOptions}&language={lang}");

        if (!response.IsSuccessStatusCode) return null;
       
        return await response.Content.ReadFromJsonAsync<TDto>();
    }

    public async Task<TmdbResultsPageDto?> GetSearchResultsPage(string searchQuery, int pageNumber, string lang)
    {
        var response = await _httpClient.GetAsync($"search/multi?query={Uri.EscapeDataString(searchQuery)}&include_adult=false&language={lang}&page={pageNumber}");

        if (!response.IsSuccessStatusCode) return null;

        var result = await response.Content.ReadFromJsonAsync<TmdbResultsPageDto?>();

        if (result is not null)
        {
            if (result.TotalPages > 0 && pageNumber > result.TotalPages)
            {
                return new TmdbResultsPageDto
                {
                    PageNumber = pageNumber,
                    TotalPages = result.TotalPages,
                    TotalResults = result.TotalResults
                };

            }
        }

        return result;
    }

    public async Task<TmdbResultsPageDto?>  GetDiscoverResultsPage(string mediaType, int pageNumber, string lang, Dictionary<string, string?> additionalFilters)
    {
        var filters = additionalFilters.Concat(_basicDiscoverFilters)
                      .ToDictionary(pair => pair.Key, pair => pair.Value);

        var url = QueryHelpers.AddQueryString($"discover/{mediaType}", filters);

        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode) return null;

        var result = await response.Content.ReadFromJsonAsync<TmdbResultsPageDto?>();

        if (result is not null)
        {
            if (result.TotalPages > 0 && pageNumber > result.TotalPages)
            {
                return new TmdbResultsPageDto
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
