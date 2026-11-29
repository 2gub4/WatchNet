using System.Globalization;
using Microsoft.AspNetCore.WebUtilities;
using WatchNet.Models.Dtos;
using WatchNet.Models.Dtos.Tmdb;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public class TmdbClient(HttpClient httpClient) : ITmdbClient
{
    private readonly HttpClient _httpClient = httpClient;

    private readonly Dictionary<string, string?> _basicDiscoverFilters = new()
    {
        ["include_adult"] = "false",
        ["vote_count.gte"] = "200",
        ["sort_by"] = "popularity.desc",
    };

    private async Task<TmdbResultsPageDto?> FetchPagedResultAsync(
        string baseUrl,
        int pageNumber,
        string lang,
        CancellationToken ct = default
    )
    {
        var queryParams = new Dictionary<string, string?>
        {
            ["page"] = pageNumber.ToString(CultureInfo.InvariantCulture),
            ["language"] = lang,
        };

        var finalUrl = QueryHelpers.AddQueryString(baseUrl, queryParams);

        var response = await _httpClient.GetAsync(finalUrl, ct);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<TmdbResultsPageDto>(cancellationToken: ct);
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
        var filters = new Dictionary<string, string?>(_basicDiscoverFilters);

        foreach (var (key, value) in additionalFilters)
        {
            filters[key] = value;
        }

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

    public async Task<List<TmdbMediaPreviewDto>> GetUpcomingMediaAsync(
        string mediaType,
        DateOnly fromDate,
        DateOnly toDate,
        string lang = "en-US",
        int maxCount = 8,
        CancellationToken ct = default
    )
    {
        var (gteKey, lteKey) = mediaType switch
        {
            "movie" => ("primary_release_date.gte", "primary_release_date.lte"),
            "tv" => ("first_air_date.gte", "first_air_date.lte"),
            _ => throw new ArgumentOutOfRangeException(
                nameof(mediaType),
                mediaType,
                "Supported media types for upcoming releases are 'movie' and 'tv'."
            ),
        };

        var limit = Math.Clamp(maxCount, 2, 8);

        var filters = new Dictionary<string, string?>(_basicDiscoverFilters)
        {
            ["vote_count.gte"] = "0",
            ["sort_by"] = "popularity.desc",
            [gteKey] = fromDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            [lteKey] = toDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        };

        var url = QueryHelpers.AddQueryString($"discover/{mediaType}", filters);
        var page = await FetchPagedResultAsync(url, pageNumber: 1, lang, ct);

        if (page?.Results is null || page.Results.Count == 0)
            return [];

        return
        [
            .. page
                .Results.OfType<TmdbMediaPreviewDto>()
                .Where(item =>
                    !string.IsNullOrWhiteSpace(mediaType == "movie" ? item.Title : item.Name)
                    && item.ParsedReleaseDate is { } releaseDate
                    && releaseDate >= fromDate
                    && releaseDate <= toDate
                )
                .OrderByDescending(item => item.Popularity)
                .Take(limit),
        ];
    }
}
