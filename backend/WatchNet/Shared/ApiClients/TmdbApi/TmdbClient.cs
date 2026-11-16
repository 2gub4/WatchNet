using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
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

    private async Task<TmdbResultsPageDto?> FetchPagedResultAsync(
        string baseUrl,
        int pageNumber,
        string lang
    )
    {
        var queryParams = new Dictionary<string, string?>
        {
            ["page"] = pageNumber.ToString(),
            ["language"] = lang,
        };

        var finalUrl = QueryHelpers.AddQueryString(baseUrl, queryParams);

        var response = await _httpClient.GetAsync(finalUrl);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<TmdbResultsPageDto>();
    }

    public async Task<TDto?> GetMediaDetailsAsync<TDto>(int tmdbId, string lang)
        where TDto : class, ITmdbMediaDto
    {
        var response = await _httpClient.GetAsync(
            $"{TDto.MediaTypeString}/{tmdbId}?append_to_response={TDto.AppendToResponseOptions}&language={lang}"
        );

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<TDto>();
    }

    public Task<TmdbResultsPageDto?> GetSearchResultsPage(
        string searchQuery,
        int pageNumber,
        string lang
    )
    {
        var url = $"search/multi?query={Uri.EscapeDataString(searchQuery)}&include_adult=false";
        return FetchPagedResultAsync(url, pageNumber, lang);
    }

    public Task<TmdbResultsPageDto?> GetDiscoverResultsPage(
        string mediaType,
        int pageNumber,
        string lang,
        Dictionary<string, string?> additionalFilters
    )
    {
        var filters = additionalFilters
            .Concat(_basicDiscoverFilters)
            .ToDictionary(pair => pair.Key, pair => pair.Value);

        var url = QueryHelpers.AddQueryString($"discover/{mediaType}", filters);
        return FetchPagedResultAsync(url, pageNumber, lang);
    }

    public Task<TmdbResultsPageDto?> GetListResultPage(
        string mediaType,
        string listType,
        int pageNumber,
        string lang,
        string? regionFilter
    )
    {
        var url = QueryHelpers.AddQueryString(
            $"{mediaType}/{listType}",
            new Dictionary<string, string?> { ["region"] = regionFilter }
        );
        return FetchPagedResultAsync(url, pageNumber, lang);
    }

    public Task<TmdbResultsPageDto?> GetTrendingResultsPage(
        string mediaType,
        string timeWindow,
        int pageNumber,
        string lang
    )
    {
        var url = $"trending/{mediaType}/{timeWindow}";
        return FetchPagedResultAsync(url, pageNumber, lang);
    }
}
