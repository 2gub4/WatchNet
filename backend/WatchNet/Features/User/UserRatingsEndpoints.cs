using System.Security.Claims;
using WatchNet.Data;
using WatchNet.Data.Queries;
using WatchNet.Models.Ratings;
using WatchNet.Shared.Auth;
using WatchNet.Shared.Utilities;

namespace WatchNet.Features.User;

public static class UserRatingsEndpoints
{
    private const string UnsupportedMediaTypeMessage =
        "Ratings are only supported for movies and TV series.";

    public static void MapRatingsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
                "ratings/{mediaType}/{tmdbId:int}",
                async (
                    string mediaType,
                    int tmdbId,
                    IWatchNetDbContext dbContext,
                    CancellationToken cancellationToken
                ) =>
                {
                    if (!MediaTypeParser.TryParse(mediaType, out var parsedMediaType))
                        return Results.BadRequest(UnsupportedMediaTypeMessage);

                    var ratings = await dbContext.GetMediaRatingsAsync(
                        tmdbId,
                        parsedMediaType,
                        excludeUserId: null,
                        cancellationToken
                    );

                    return Results.Ok(ratings);
                }
            )
            .AllowAnonymous()
            .WithName("GetMediaRatings");

        //możliwe że ten endpoint trzeba będzie przenieśc do Features/User/Profile, póki co zostaje
        app.MapGet(
                "user/{username}/profile/ratings",
                async (
                    string username,
                    IWatchNetDbContext dbContext,
                    CancellationToken cancellationToken
                ) =>
                {
                    var ratings = await dbContext.GetUserProfileRatingsAsync(
                        username,
                        cancellationToken
                    );

                    return ratings is null
                        ? Results.NotFound("No ratings posted by user.")
                        : Results.Ok(ratings);
                }
            )
            .AllowAnonymous()
            .WithName("GetUserProfileRatings");

        var rating = app.MapGroup("user/rating").RequireAuthorization(AuthPolicies.ConfirmedEmail);

        rating
            .MapPost(
                "{mediaType}/{tmdbId:int}",
                async (
                    string mediaType,
                    int tmdbId,
                    CreateRatingDto ratingDto,
                    ClaimsPrincipal principal,
                    IWatchNetDbContext dbContext,
                    CancellationToken cancellationToken
                ) =>
                {
                    var userId = principal.GetUserId();
                    if (userId is null)
                        return Results.Unauthorized();

                    if (!MediaTypeParser.TryParse(mediaType, out var parsedMediaType))
                        return Results.BadRequest(UnsupportedMediaTypeMessage);

                    var status = await dbContext.CreateRatingAsync(
                        userId,
                        tmdbId,
                        parsedMediaType,
                        ratingDto,
                        cancellationToken
                    );

                    return status switch
                    {
                        RatingStatus.Created => Results.Created(),
                        RatingStatus.MediaNotFound => Results.NotFound("Media item not found."),
                        RatingStatus.AlreadyRated => Results.Conflict(
                            "Media has already been rated by the user."
                        ),
                        _ => Results.BadRequest(),
                    };
                }
            )
            .WithName("CreateUserRating");

        rating
            .MapPut(
                "{mediaType}/{tmdbId:int}",
                async (
                    string mediaType,
                    int tmdbId,
                    UpdateRatingDto ratingDto,
                    ClaimsPrincipal principal,
                    IWatchNetDbContext dbContext,
                    CancellationToken cancellationToken
                ) =>
                {
                    var userId = principal.GetUserId();
                    if (userId is null)
                        return Results.Unauthorized();

                    if (!MediaTypeParser.TryParse(mediaType, out var parsedMediaType))
                        return Results.BadRequest(UnsupportedMediaTypeMessage);

                    var status = await dbContext.UpdateRatingAsync(
                        userId,
                        tmdbId,
                        parsedMediaType,
                        ratingDto,
                        cancellationToken
                    );

                    return status switch
                    {
                        RatingStatus.Updated => Results.Ok(),
                        RatingStatus.NotFound => Results.NotFound("Rating not found."),
                        _ => Results.BadRequest(),
                    };
                }
            )
            .WithName("UpdateUserRating");

        rating
            .MapDelete(
                "{mediaType}/{tmdbId:int}",
                async (
                    string mediaType,
                    int tmdbId,
                    ClaimsPrincipal principal,
                    IWatchNetDbContext dbContext,
                    CancellationToken cancellationToken
                ) =>
                {
                    var userId = principal.GetUserId();
                    if (userId is null)
                        return Results.Unauthorized();

                    if (!MediaTypeParser.TryParse(mediaType, out var parsedMediaType))
                        return Results.BadRequest(UnsupportedMediaTypeMessage);

                    var status = await dbContext.DeleteRatingAsync(
                        userId,
                        tmdbId,
                        parsedMediaType,
                        cancellationToken
                    );

                    return status switch
                    {
                        RatingStatus.Deleted => Results.NoContent(),
                        RatingStatus.NotFound => Results.NotFound("Rating not found."),
                        _ => Results.BadRequest(),
                    };
                }
            )
            .WithName("DeleteUserRating");
    }
}
