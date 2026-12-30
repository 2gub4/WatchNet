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
    public static Task<List<RatingDto>> GetUserRatingsAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int? take = null,
        CancellationToken ct = default
    )
    {
        IQueryable<Rating> query = dbContext
            .Ratings.AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.UpdatedAt ?? r.CreatedAt);

        if (take.HasValue)
            query = query.Take(take.Value);

        return query
            .Select(RatingDto.WithMediaProjection)
            .ToListAsync(ct);
    }

    public static async Task<(RatingStatus Status, RatingDto? Rating)> CreateRatingAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int tmdbId,
        MediaType mediaType,
        CreateRatingDto ratingDto,
        CancellationToken ct
    )
    {
        var mediaItemId = await dbContext.FindMediaItemIdAsync(mediaType, tmdbId, ct);

        if (mediaItemId is null)
            return (RatingStatus.MediaNotFound, null);

        if (await dbContext.RatingExistsAsync(userId, mediaItemId.Value, ct))
            return (RatingStatus.AlreadyRated, null);

        try
        {
            var ratingId = await dbContext.ExecuteInTransactionAsync(
                async innerCt =>
                {
                    var toWatchListIdToClear = await dbContext.PrepareRatingListsSyncAsync(
                        userId,
                        mediaItemId.Value,
                        innerCt
                    );

                    var rating = ratingDto.ToEntity(userId, mediaItemId.Value);
                    dbContext.Ratings.Add(rating);
                    await dbContext.SaveChangesAsync(innerCt);

                    if (toWatchListIdToClear.HasValue)
                    {
                        await dbContext
                            .ListItems.Where(li =>
                                li.UserListId == toWatchListIdToClear.Value
                                && li.MediaItemId == mediaItemId.Value
                            )
                            .ExecuteDeleteAsync(innerCt);
                    }

                    return rating.Id;
                },
                ct
            );

            var createdRating = await dbContext
                .Ratings.AsNoTracking()
                .Where(r => r.Id == ratingId)
                .Select(RatingDto.Projection)
                .FirstOrDefaultAsync(ct);

            return (RatingStatus.Created, createdRating);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            dbContext.ChangeTracker.Clear();
            return (RatingStatus.AlreadyRated, null);
        }
    }

    public static async Task<(RatingStatus Status, RatingDto? Rating)> UpdateRatingAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int tmdbId,
        MediaType mediaType,
        UpdateRatingDto ratingDto,
        CancellationToken ct
    )
    {
        var existingRating = await dbContext.FindUserRatingAsync(userId, tmdbId, mediaType, ct);

        if (existingRating is null)
            return (RatingStatus.NotFound, null);

        existingRating.OverallScore = CreateRatingDto.NormalizeScore(ratingDto.OverallScore);
        existingRating.Comment = CreateRatingDto.NormalizeComment(ratingDto.Comment);
        existingRating.UpdatedAt = DateTime.UtcNow;

        RatingSubscoresQueries.SyncSubscores(existingRating, ratingDto.Subscores);

        await dbContext.SaveChangesAsync(ct);

        var updatedRating = await dbContext
            .Ratings.AsNoTracking()
            .Where(r => r.Id == existingRating.Id)
            .Select(RatingDto.Projection)
            .FirstOrDefaultAsync(ct);

        return (RatingStatus.Updated, updatedRating);
    }

    public static Task<RatingStatus> DeleteRatingAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int tmdbId,
        MediaType mediaType,
        CancellationToken ct
    ) =>
        dbContext.ExecuteInTransactionAsync(
            async innerCt =>
            {
                var deleted = await dbContext
                    .Ratings.Where(r =>
                        r.UserId == userId
                        && r.MediaItem.TmdbId == tmdbId
                        && r.MediaItem.MediaType == mediaType
                    )
                    .ExecuteDeleteAsync(innerCt);

                if (deleted == 0)
                    return RatingStatus.NotFound;

                await dbContext.RemoveMediaFromSystemListAsync(
                    userId,
                    ListType.Rated,
                    mediaType,
                    tmdbId,
                    innerCt
                );

                return RatingStatus.Deleted;
            },
            ct,
            shouldCommit: status => status == RatingStatus.Deleted
        );

    public static Task<Rating?> FindUserRatingAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int tmdbId,
        MediaType mediaType,
        CancellationToken ct
    ) =>
        dbContext
            .Ratings.Include(r => r.Subscores)
            .FirstOrDefaultAsync(
                r =>
                    r.UserId == userId
                    && r.MediaItem.TmdbId == tmdbId
                    && r.MediaItem.MediaType == mediaType,
                ct
            );

    public static Task<bool> RatingExistsAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int mediaItemId,
        CancellationToken ct
    ) =>
        dbContext
            .Ratings.AsNoTracking()
            .AnyAsync(r => r.UserId == userId && r.MediaItemId == mediaItemId, ct);

    public static Task<bool> RatingExistsByIdAsync(
        this IWatchNetDbContext dbContext,
        int ratingId,
        CancellationToken ct
    ) => dbContext.Ratings.AsNoTracking().AnyAsync(r => r.Id == ratingId, ct);
}