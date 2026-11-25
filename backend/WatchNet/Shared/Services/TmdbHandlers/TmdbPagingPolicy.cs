namespace WatchNet.Shared.Services.TmdbHandlers;

using Microsoft.AspNetCore.Http;

public static class TmdbPagingPolicy
{
    public static (int PageNumber, IResult? Error) ParsePageNumber(int? subject)
    {
        return subject switch
        {
            null or <= 1 => (1, null),
            > 1 and <= 500 => (subject.Value, null),
            _ => (0, Results.BadRequest("Maximum page number is 500.")),
        };
    }
}
