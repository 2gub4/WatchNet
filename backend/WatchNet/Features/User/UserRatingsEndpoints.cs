using WatchNet.Data;
using WatchNet.Data.Enums;
using WatchNet.Shared.Services;

namespace WatchNet.Features.User;

public static class UserRatingsEndpoints
{
    public static void MapRatingsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
                "ratings/{mediaType}/{tmdbId:int}",
                async (
                    MediaType mediaType,
                    int tmdbId,
                    IWatchNetDbContext dbContext,
                    CancellationToken cancellationToken
                ) =>
                {
                    if (mediaType is not (MediaType.Movie or MediaType.TvSeries))
                        return Results.BadRequest(
                            "Ratings are only supported for movies and TV series."
                        );

                    var ratings = await dbContext.GetMediaRatingsAsync(
                        tmdbId,
                        mediaType,
                        excludeUserId: null,
                        cancellationToken
                    );

                    return Results.Ok(ratings);
                }
            )
            .AllowAnonymous()
            .WithName("GetMediaRatings");

        var ratings = app.MapGroup("user/ratings");
    }
}
