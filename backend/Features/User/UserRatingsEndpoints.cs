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
                    CancellationToken ct
                ) =>
                {
                    if (!MediaTypeParser.TryParse(mediaType, out var parsedMediaType))
                        return Results.BadRequest(UnsupportedMediaTypeMessage);

                    var ratings = await dbContext.GetMediaRatingsAsync(
                        tmdbId,
                        parsedMediaType,
                        excludeUserId: null,
                        ct
                    );

                    return Results.Ok(ratings);
                }
            )
            .AllowAnonymous()
            .WithName("GetRatingsForMedia");

        //dodać paging jak zajdzie potrzeba
        app.MapGet(
            "user/{username}/ratings",
            async (
                string username,
                ClaimsPrincipal principal,
                HttpContext context,
                ProfileAccessService accessService,
                IWatchNetDbContext dbContext, 
                CancellationToken ct
            ) =>
            {
                var accessResult = await accessService.ResolveAccessAsync(
                    principal,
                    context,
                    username,
                    requirePublicProfile: true,
                    ct
                );

                if (accessResult.Status != ProfileAccessStatus.Allowed)
                {
                    return accessResult.Status switch {
                        ProfileAccessStatus.Unauthorized => Results.Unauthorized(),
                        ProfileAccessStatus.NotFound => Results.NotFound(),
                        ProfileAccessStatus.Forbidden => Results.Forbid(),
                        _ => Results.Forbid(),
                    };
                }

                var ratings = await dbContext.GetUserRatingsAsync(
                    accessResult.Target!.Id,
                    ct: ct
                );

                return Results.Ok(ratings);
            }
        )
        .RequireAuthorization()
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
                    CancellationToken ct
                ) =>
                {
                    var userId = principal.GetUserId();
                    if (userId is null)
                        return Results.Unauthorized();

                    if (!MediaTypeParser.TryParse(mediaType, out var parsedMediaType))
                        return Results.BadRequest(UnsupportedMediaTypeMessage);

                    var (status, createdRating) = await dbContext.CreateRatingAsync(
                        userId,
                        tmdbId,
                        parsedMediaType,
                        ratingDto,
                        ct
                    );

                    return status switch
                    {
                        RatingStatus.Created => Results.Created(
                            $"/ratings/{mediaType}/{tmdbId}",
                            createdRating
                        ),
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
                    CancellationToken ct
                ) =>
                {
                    var userId = principal.GetUserId();
                    if (userId is null)
                        return Results.Unauthorized();

                    if (!MediaTypeParser.TryParse(mediaType, out var parsedMediaType))
                        return Results.BadRequest(UnsupportedMediaTypeMessage);

                    var (status, updatedRating) = await dbContext.UpdateRatingAsync(
                        userId,
                        tmdbId,
                        parsedMediaType,
                        ratingDto,
                        ct
                    );

                    return status switch
                    {
                        RatingStatus.Updated => Results.Ok(updatedRating),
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
                    CancellationToken ct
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
                        ct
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
