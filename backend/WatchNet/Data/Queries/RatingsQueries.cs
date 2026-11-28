using Microsoft.EntityFrameworkCore;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Models.Ratings;

namespace WatchNet.Data.Queries;

public enum RatingStatus
{
    Created,
    Updated,
    Deleted,
    AlreadyRated,
    MediaNotFound,
    NotFound,
}

public static class RatingsQueries
{
    public static async Task<RatingStatus> CreateRatingAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int tmdbId,
        MediaType mediaType,
        CreateRatingDto ratingDto,
        CancellationToken cancellationToken
    )
    {
        var mediaItemId = await dbContext.FindMediaItemIdAsync(
            mediaType,
            tmdbId,
            cancellationToken
        );

        if (mediaItemId is null)
            return RatingStatus.MediaNotFound;

        if (await dbContext.RatingExistsAsync(userId, mediaItemId.Value, cancellationToken))
            return RatingStatus.AlreadyRated;

        try
        {
            return await dbContext.ExecuteInTransactionAsync(
                async ct =>
                {
                    var toWatchListIdToClear = await dbContext.PrepareRatingListsSyncAsync(
                        userId,
                        mediaItemId.Value,
                        ct
                    );

                    dbContext.Ratings.Add(ratingDto.ToEntity(userId, mediaItemId.Value));
                    await dbContext.SaveChangesAsync(ct);

                    if (toWatchListIdToClear.HasValue)
                    {
                        await dbContext
                            .ListItems.Where(li =>
                                li.UserListId == toWatchListIdToClear.Value
                                && li.MediaItemId == mediaItemId.Value
                            )
                            .ExecuteDeleteAsync(ct);
                    }

                    return RatingStatus.Created;
                },
                cancellationToken
            );
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return RatingStatus.AlreadyRated;
        }
    }

    public static async Task<RatingStatus> UpdateRatingAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int tmdbId,
        MediaType mediaType,
        UpdateRatingDto ratingDto,
        CancellationToken cancellationToken
    )
    {
        var existingRating = await dbContext.FindUserRatingAsync(
            userId,
            tmdbId,
            mediaType,
            cancellationToken
        );

        if (existingRating is null)
            return RatingStatus.NotFound;

        existingRating.OverallScore = CreateRatingDto.NormalizeScore(ratingDto.OverallScore);
        existingRating.Comment = CreateRatingDto.NormalizeComment(ratingDto.Comment);
        existingRating.UpdatedAt = DateTime.UtcNow;

        RatingSubscoresQueries.SyncSubscores(existingRating, ratingDto.Subscores);

        await dbContext.SaveChangesAsync(cancellationToken);

        return RatingStatus.Updated;
    }

    public static Task<RatingStatus> DeleteRatingAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int tmdbId,
        MediaType mediaType,
        CancellationToken cancellationToken
    ) =>
        dbContext.ExecuteInTransactionAsync(
            async ct =>
            {
                var deleted = await dbContext
                    .Ratings.Where(r =>
                        r.UserId == userId
                        && r.MediaItem.TmdbId == tmdbId
                        && r.MediaItem.MediaType == mediaType
                    )
                    .ExecuteDeleteAsync(ct);

                if (deleted == 0)
                    return RatingStatus.NotFound;

                await dbContext.RemoveMediaFromSystemListAsync(
                    userId,
                    ListType.Rated,
                    mediaType,
                    tmdbId,
                    ct
                );

                return RatingStatus.Deleted;
            },
            cancellationToken
        );

    public static Task<Rating?> FindUserRatingAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int tmdbId,
        MediaType mediaType,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .Ratings.Include(r => r.Subscores)
            .FirstOrDefaultAsync(
                r =>
                    r.UserId == userId
                    && r.MediaItem.TmdbId == tmdbId
                    && r.MediaItem.MediaType == mediaType,
                cancellationToken
            );

    public static Task<bool> RatingExistsAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int mediaItemId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .Ratings.AsNoTracking()
            .AnyAsync(r => r.UserId == userId && r.MediaItemId == mediaItemId, cancellationToken);

    public static Task<bool> RatingExistsByIdAsync(
        this IWatchNetDbContext dbContext,
        int ratingId,
        CancellationToken cancellationToken
    ) => dbContext.Ratings.AsNoTracking().AnyAsync(r => r.Id == ratingId, cancellationToken);
}
