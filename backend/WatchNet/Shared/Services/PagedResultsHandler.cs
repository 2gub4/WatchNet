using Microsoft.AspNetCore.Http;
using WatchNet.Models.Dtos.Tmdb;

namespace WatchNet.Shared.Services;

public static class PagedResultsHandler
{
    public static IResult GetPagedHttpResult(
        this TmdbResultsPageDto? resultsDto,
        int? pageNumber = null
    )
    {
        return resultsDto switch
        {
            null => Results.NotFound(),
            { TotalPages: > 0 } dto when pageNumber > dto.TotalPages => Results.BadRequest(
                "Page number exceeds total pages."
            ),
            { Results.Count: 0 } => Results.Ok(),
            _ => Results.Ok(resultsDto),
        };
    }
}
