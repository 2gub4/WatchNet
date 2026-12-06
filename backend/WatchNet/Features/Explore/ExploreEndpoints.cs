using WatchNet.Features.Media.TmdbHandlers;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Utilities;

namespace WatchNet.Features.Explore;

public static class ExploreEndpoints
{
    public static void MapExploreEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
            "/discover/{mediaType}",
            (
                string mediaType,
                int? page,
                HttpContext context,
                ITmdbClient tmdbClient,
                CancellationToken ct
            ) =>
            {
                if (!MediaTypeParser.TryParse(mediaType, out var parsedMediaType))
                    return Task.FromResult(Results.BadRequest("Wrong media type provided"));

                return ExecutePagedRequestAsync(
                    page,
                    context,
                    (p, lang) =>
                        tmdbClient.GetDiscoverResultsPage(parsedMediaType, p, lang, [], ct)
                );
            }
        );

        var search = app.MapGroup("/search");

        search.MapGet(
            "/multi",
            (
                string searchQuery,
                int? page,
                HttpContext context,
                ITmdbClient tmdbClient,
                CancellationToken ct
            ) =>
            {
                if (string.IsNullOrWhiteSpace(searchQuery))
                    return Task.FromResult(Results.BadRequest("No query input provided"));

                return ExecutePagedRequestAsync(
                    page,
                    context,
                    (p, lang) => tmdbClient.GetSearchResultsPage(searchQuery, p, lang, ct)
                );
            }
        );

        app.MapGet(
            "/trending/{mediaType}/{timeWindow}",
            (
                string mediaType,
                string timeWindow,
                int? page,
                HttpContext context,
                ITmdbClient tmdbClient,
                CancellationToken ct
            ) =>
            {
                if (!MediaTypeParser.TryParse(mediaType, out var parsedMediaType))
                    return Task.FromResult(Results.BadRequest("Wrong media type provided"));

                var normalizedWindow = timeWindow.Trim().ToLowerInvariant();
                if (normalizedWindow is not ("day" or "week"))
                    return Task.FromResult(Results.BadRequest("Wrong time window provided"));

                return ExecutePagedRequestAsync(
                    page,
                    context,
                    (p, lang) =>
                        tmdbClient.GetTrendingResultsPage(
                            parsedMediaType,
                            normalizedWindow,
                            p,
                            lang,
                            ct
                        )
                );
            }
        );
    }

    private static async Task<IResult> ExecutePagedRequestAsync(
        int? page,
        HttpContext context,
        Func<int, string, Task<TmdbResultsPageDto?>> fetchOperation
    )
    {
        var (pageNumber, error) = TmdbPagingPolicy.ParsePageNumber(page);

        if (error is not null)
            return error;

        var language = context.Request.GetLanguageFromRequest();
        var results = await fetchOperation(pageNumber, language);

        return PagedResultsHandler.GetPagedHttpResult(results);
    }
}
