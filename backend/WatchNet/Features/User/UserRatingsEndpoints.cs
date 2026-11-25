using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using WatchNet.Data;
using WatchNet.Data.Enums;
using WatchNet.Models.Media;
using WatchNet.Models.Ratings;
using WatchNet.Shared.Helpers;
using WatchNet.Shared.Services.Queries;

namespace WatchNet.Features.User;

public static class UserRatingsEndpoints
{
    private const string UnsupportedMediaTypeMessage =
        "Ratings are only supported for movies and TV series.";

    public record CreateRatingRequest(
        MediaItemDto? MediaItem = null,
        [Required] CreateRatingDto? Rating = null
    );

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
                    if (!TryParseMediaType(mediaType, out var parsedMediaType))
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

                    if (ratings is null)
                        return Results.NotFound("No ratings posted by user");

                    return Results.Ok(ratings);
                }
            )
            .AllowAnonymous()
            .WithName("GetUserProfileRatings");

        var rating = app.MapGroup("user/rating").RequireAuthorization();

        rating
            .MapPost(
                "{mediaType}/{tmdbId:int}",
                async (
                    string mediaType,
                    int tmdbId,
                    CreateRatingRequest? request,
                    ClaimsPrincipal principal,
                    IWatchNetDbContext dbContext,
                    CancellationToken cancellationToken
                ) =>
                {
                    var userId = UidExtractor.GetUserId(principal);
                    if (userId is null)
                        return Results.Unauthorized();

                    if (!TryParseMediaType(mediaType, out var parsedMediaType))
                        return Results.BadRequest(UnsupportedMediaTypeMessage);

                    if (request?.Rating is null)
                        return Results.BadRequest("Rating is required.");

                    if (
                        request.MediaItem is not null
                        && (
                            request.MediaItem.TmdbId != tmdbId
                            || request.MediaItem.MediaType != parsedMediaType
                        )
                    )
                        return Results.BadRequest("Media item does not match route parameters.");

                    var result = await dbContext.CreateRatingAsync(
                        userId,
                        tmdbId,
                        parsedMediaType,
                        request.MediaItem,
                        request.Rating,
                        cancellationToken
                    );

                    return result.Status switch
                    {
                        CreateRatingStatus.MediaNotFound => Results.NotFound(
                            "Media item not found. Provide mediaItem in the request body."
                        ),
                        CreateRatingStatus.AlreadyRated => Results.Conflict(
                            "Media has already been rated by the user."
                        ),
                        _ => Results.Created(
                            $"/user/rating/{mediaType.Trim().ToLowerInvariant()}/{tmdbId}",
                            result.Rating
                        ),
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
                    UpdateRatingDto? request,
                    ClaimsPrincipal principal,
                    IWatchNetDbContext dbContext,
                    CancellationToken cancellationToken
                ) =>
                {
                    var userId = UidExtractor.GetUserId(principal);
                    if (userId is null)
                        return Results.Unauthorized();

                    if (!TryParseMediaType(mediaType, out var parsedMediaType))
                        return Results.BadRequest(UnsupportedMediaTypeMessage);

                    if (request is null)
                        return Results.BadRequest("Rating is required.");

                    var dto = await dbContext.UpdateRatingAsync(
                        userId,
                        tmdbId,
                        parsedMediaType,
                        request,
                        cancellationToken
                    );

                    if (dto is null)
                        return Results.NotFound("Rating not found or does not belong to the user.");

                    return Results.Ok(dto);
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
                    var userId = UidExtractor.GetUserId(principal);
                    if (userId is null)
                        return Results.Unauthorized();

                    if (!TryParseMediaType(mediaType, out var parsedMediaType))
                        return Results.BadRequest(UnsupportedMediaTypeMessage);

                    var deleted = await dbContext.DeleteRatingAsync(
                        userId,
                        tmdbId,
                        parsedMediaType,
                        cancellationToken
                    );

                    if (!deleted)
                        return Results.NotFound("Rating not found or does not belong to the user.");

                    return Results.NoContent();
                }
            )
            .WithName("DeleteUserRating");
    }

    private static bool TryParseMediaType(string value, out MediaType mediaType)
    {
        switch (value.Trim().ToLowerInvariant())
        {
            case "movie":
                mediaType = MediaType.Movie;
                return true;
            case "tv":
            case "tvseries":
            case "tv-series":
                mediaType = MediaType.TvSeries;
                return true;
            default:
                mediaType = default;
                return false;
        }
    }
}
