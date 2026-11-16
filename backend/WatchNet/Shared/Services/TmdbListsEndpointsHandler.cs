using Microsoft.AspNetCore.Http;
using WatchNet.Shared.ApiClients;
using WatchNet.Shared.ApiClients.TmdbApi;

namespace WatchNet.Shared.Services;

public static class TmdbListsEndpointsHandler
{
    public static Func<
        int?,
        HttpContext,
        ITmdbClient,
        Task<IResult>
    > CreateTmdbListsEndpointsHandler(string mediaType, string listType)
    {
        return async (page, context, tmdbClient) =>
        {
            var (pageNumber, error) = TmdbPagingPolicy.ParsePageNumber(page);

            if (error is not null)
                return error;

            var results = await tmdbClient.GetListResultPage(
                mediaType,
                listType,
                pageNumber,
                context.Request.GetLanguageFromRequest(),
                null
            );

            return PagedResultsHandler.GetPagedHttpResult(results, pageNumber);
        };
    }
}
