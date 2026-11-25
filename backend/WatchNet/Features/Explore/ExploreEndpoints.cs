using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Services.TmdbHandlers;
using WatchNet.Shared.Utilities;

namespace WatchNet.Features.Explore;

public static class ExploreEndpoints
{
    public static void MapExploreEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
            "/discover/{mediaType}",
            (string mediaType, int? page, HttpContext context, ITmdbClient tmdbClient) =>
                ExecutePagedRequestAsync(page, context, (p, lang) =>
                    tmdbClient.GetDiscoverResultsPage(mediaType, p, lang, [])
                )
        );

        var search = app.MapGroup("/search");

        search.MapGet(
            "/multi",
            (string searchQuery, int? page, HttpContext context, ITmdbClient tmdbClient) =>
            {
                if (string.IsNullOrWhiteSpace(searchQuery))
                    return Task.FromResult(Results.BadRequest("No query input provided"));

                return ExecutePagedRequestAsync(page, context, (p, lang) =>
                    tmdbClient.GetSearchResultsPage(searchQuery, p, lang)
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
                ITmdbClient tmdbClient
            ) =>
            {
                if (mediaType is not ("tv" or "movie"))
                    return Task.FromResult(Results.BadRequest("Wrong media type provided"));

                if (timeWindow is not ("day" or "week"))
                    return Task.FromResult(Results.BadRequest("Wrong time window provided"));

                return ExecutePagedRequestAsync(page, context, (p, lang) =>
                    tmdbClient.GetTrendingResultsPage(mediaType, timeWindow, p, lang)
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
