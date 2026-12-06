using WatchNet.Data.Enums;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Utilities;

namespace WatchNet.Features.Media.TmdbHandlers;

public static class TmdbListsEndpointsHandler
{
    public static Func<
        int?,
        HttpContext,
        ITmdbClient,
        CancellationToken,
        Task<IResult>
    > CreateTmdbListsEndpointsHandler(MediaType mediaType, string listType)
    {
        return async (page, context, tmdbClient, ct) =>
        {
            var (pageNumber, error) = TmdbPagingPolicy.ParsePageNumber(page);

            if (error is not null)
                return error;

            var results = await tmdbClient.GetListResultPage(
                mediaType,
                listType,
                pageNumber,
                context.Request.GetLanguageFromRequest(),
                null,
                ct
            );

            return PagedResultsHandler.GetPagedHttpResult(results, pageNumber);
        };
    }
}
