using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.WebUtilities;
using WatchNet.Data.Enums;
using WatchNet.Models.Dtos;
using WatchNet.Models.Dtos.Tmdb;

namespace WatchNet.Shared.ApiClients.TmdbApi;

public class TmdbClient(HttpClient httpClient) : ITmdbClient
{
    private const string CuratedOriginalLanguages = "en|pl|de|fr|es|it|sv|da|no|ja|ko";
    private const string WesternOriginalLanguages = "en|de|fr|es|it|sv|da|no";
    private const string ExcludedTvGenres = "10763,10764,10767";
    private const string ScriptedAndDocTvTypes = "0|2|4";
    private const string MainstreamMovieReleaseTypes = "2|3|4";

    private readonly HttpClient _httpClient = httpClient;

    private readonly Dictionary<string, string?> _basicDiscoverFilters = new()
    {
        ["include_adult"] = "false",
        ["vote_count.gte"] = "100",
        ["sort_by"] = "popularity.desc",
        ["with_original_language"] = CuratedOriginalLanguages,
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

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TmdbResultsPageDto>(ct);
    }

    public async Task<TDto?> GetMediaDetailsAsync<TDto>(
        int tmdbId,
        string lang = "en-US",
        CancellationToken ct = default
    )
        where TDto : class, ITmdbMediaDto
    {
        var response = await _httpClient.GetAsync(
            $"{TDto.MediaTypeString}/{tmdbId}?append_to_response={TDto.AppendToResponseOptions}&language={lang}",
            ct
        );

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TDto>(ct);
    }

    public async Task<TmdbTvSeasonDto?> GetTvSeasonDetailsAsync(
        int seriesId,
        int seasonNumber,
        string lang = "en-US",
        CancellationToken ct = default
    )
    {
        var response = await _httpClient.GetAsync(
            $"tv/{seriesId}/season/{seasonNumber}?append_to_response=credits&language={lang}",
            ct
        );

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TmdbTvSeasonDto>(ct);
    }

    public Task<TmdbResultsPageDto?> GetSearchResultsPage(
        string searchQuery,
        int pageNumber,
        string lang,
        CancellationToken ct = default
    )
    {
        var url = $"search/multi?query={Uri.EscapeDataString(searchQuery)}&include_adult=false";
        return FetchPagedResultAsync(url, pageNumber, lang, ct);
    }

    public Task<TmdbResultsPageDto?> GetDiscoverResultsPage(
        MediaType mediaType,
        int pageNumber,
        string lang,
        Dictionary<string, string?> additionalFilters,
        CancellationToken ct = default
    )
    {
        var filters = new Dictionary<string, string?>(_basicDiscoverFilters);

        if (mediaType == MediaType.Movie)
        {
            filters["with_release_type"] = MainstreamMovieReleaseTypes;
        }
        else if (mediaType == MediaType.TvSeries)
        {
            filters["without_genres"] = ExcludedTvGenres;
            filters["with_type"] = ScriptedAndDocTvTypes;
        }

        foreach (var (key, value) in additionalFilters)
        {
            filters[key] = value;
        }

        var url = QueryHelpers.AddQueryString($"discover/{mediaType.ToTmdbPath()}", filters);
        return FetchPagedResultAsync(url, pageNumber, lang, ct);
    }

    public Task<TmdbResultsPageDto?> GetListResultPage(
        MediaType mediaType,
        string listType,
        int pageNumber,
        string lang,
        string? regionFilter,
        CancellationToken ct = default
    )
    {
        if (
            mediaType is MediaType.Movie or MediaType.TvSeries
            && string.Equals(listType, "popular", StringComparison.OrdinalIgnoreCase)
        )
        {
            var popularFilters = new Dictionary<string, string?>();

            if (!string.IsNullOrWhiteSpace(regionFilter))
                popularFilters["region"] = regionFilter;

            return GetDiscoverResultsPage(mediaType, pageNumber, lang, popularFilters, ct);
        }

        var url = QueryHelpers.AddQueryString(
            $"{mediaType.ToTmdbPath()}/{listType}",
            new Dictionary<string, string?> { ["region"] = regionFilter }
        );
        return FetchPagedResultAsync(url, pageNumber, lang, ct);
    }

    public Task<TmdbResultsPageDto?> GetTrendingResultsPage(
        MediaType mediaType,
        string timeWindow,
        int pageNumber,
        string lang,
        CancellationToken ct = default
    )
    {
        var url = $"trending/{mediaType.ToTmdbPath()}/{timeWindow.ToLowerInvariant()}";
        return FetchPagedResultAsync(url, pageNumber, lang, ct);
    }

    public Task<List<TmdbMediaPreviewDto>> GetUpcomingMediaAsync(
        MediaType mediaType,
        DateOnly fromDate,
        DateOnly toDate,
        string lang = "en-US",
        int maxCount = 8,
        CancellationToken ct = default
    )
    {
        var filters = BuildUpcomingBaseFilters(mediaType, fromDate, toDate);
        filters["with_original_language"] = WesternOriginalLanguages;

        return FetchFilteredUpcomingAsync(
            mediaType,
            fromDate,
            toDate,
            filters,
            lang,
            Math.Clamp(maxCount, 2, 8),
            excludeTmdbIds: null,
            ct
        );
    }

    public Task<List<TmdbMediaPreviewDto>> GetUpcomingLocalMediaAsync(
        MediaType mediaType,
        DateOnly fromDate,
        DateOnly toDate,
        string lang = "pl-PL",
        int maxCount = 2,
        IReadOnlySet<int>? excludeTmdbIds = null,
        CancellationToken ct = default
    )
    {
        var filters = BuildUpcomingBaseFilters(mediaType, fromDate, toDate);

        if (lang.StartsWith("pl", StringComparison.OrdinalIgnoreCase))
        {
            filters["with_original_language"] = "pl";
        }
        else
        {
            filters["with_origin_country"] = "US";
            filters["with_original_language"] = "en";
        }

        return FetchFilteredUpcomingAsync(
            mediaType,
            fromDate,
            toDate,
            filters,
            lang,
            Math.Clamp(maxCount, 1, 8),
            excludeTmdbIds,
            ct
        );
    }

    private Dictionary<string, string?> BuildUpcomingBaseFilters(
        MediaType mediaType,
        DateOnly fromDate,
        DateOnly toDate
    )
    {
        var (gteKey, lteKey) = mediaType switch
        {
            MediaType.Movie => ("primary_release_date.gte", "primary_release_date.lte"),
            MediaType.TvSeries => ("first_air_date.gte", "first_air_date.lte"),
            _ => throw new ArgumentOutOfRangeException(
                nameof(mediaType),
                mediaType,
                "Supported media types for upcoming releases are 'movie' and 'tv'."
            ),
        };

        var filters = new Dictionary<string, string?>(_basicDiscoverFilters)
        {
            ["vote_count.gte"] = "0",
            ["sort_by"] = "popularity.desc",
            [gteKey] = fromDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            [lteKey] = toDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        };

        if (mediaType == MediaType.Movie)
        {
            filters["with_release_type"] = MainstreamMovieReleaseTypes;
        }
        else
        {
            filters["without_genres"] = ExcludedTvGenres;
            filters["with_type"] = ScriptedAndDocTvTypes;
        }

        return filters;
    }

    private async Task<List<TmdbMediaPreviewDto>> FetchFilteredUpcomingAsync(
        MediaType mediaType,
        DateOnly fromDate,
        DateOnly toDate,
        Dictionary<string, string?> filters,
        string lang,
        int limit,
        IReadOnlySet<int>? excludeTmdbIds,
        CancellationToken ct
    )
    {
        var url = QueryHelpers.AddQueryString($"discover/{mediaType.ToTmdbPath()}", filters);
        var page = await FetchPagedResultAsync(url, pageNumber: 1, lang, ct);

        if (page?.Results is null || page.Results.Count == 0)
            return [];

        return
        [
            .. page
                .Results.OfType<TmdbMediaPreviewDto>()
                .Where(item =>
                    (excludeTmdbIds is null || !excludeTmdbIds.Contains(item.TmdbId))
                    && !string.IsNullOrWhiteSpace(
                        mediaType == MediaType.Movie ? item.Title : item.Name
                    )
                    && item.ParsedReleaseDate is { } releaseDate
                    && releaseDate >= fromDate
                    && releaseDate <= toDate
                )
                .OrderByDescending(item => item.Popularity)
                .Take(limit),
        ];
    }
}
