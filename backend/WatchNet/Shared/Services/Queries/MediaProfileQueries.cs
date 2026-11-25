using Microsoft.EntityFrameworkCore;
using Npgsql;
using WatchNet.Data;
using WatchNet.Data.Enums;
using WatchNet.Models.Media;
using WatchNet.Models.Ratings;

namespace WatchNet.Shared.Services.Queries;

public static class MediaProfileQueries
{
    public static async Task EnsureMediaItemExistsAsync(
        this IWatchNetDbContext dbContext,
        MediaItemDto mediaItemDto,
        CancellationToken cancellationToken
    )
    {
        var exists = await dbContext
            .MediaItems.AsNoTracking()
            .AnyAsync(
                m => m.TmdbId == mediaItemDto.TmdbId && m.MediaType == mediaItemDto.MediaType,
                cancellationToken
            );

        if (exists)
            return;

        dbContext.MediaItems.Add(mediaItemDto.ToEntity());

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
            when (
                ex.InnerException is PostgresException
                {
                    SqlState: PostgresErrorCodes.UniqueViolation
                }
            )
        {
            dbContext.ChangeTracker.Clear();
        }
    }

    public static async Task<RatingDto?> GetUserRatingAsync(
        this IWatchNetDbContext dbContext,
        string? userId,
        int tmdbId,
        MediaType mediaType,
        CancellationToken cancellationToken
    )
    {
        if (userId is null)
            return null;

        return await dbContext
            .Ratings.AsNoTracking()
            .Where(r =>
                r.UserId == userId
                && r.MediaItem.TmdbId == tmdbId
                && r.MediaItem.MediaType == mediaType
            )
            .Select(RatingDto.Projection)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public static Task<List<RatingDto>> GetMediaRatingsAsync(
        this IWatchNetDbContext dbContext,
        int tmdbId,
        MediaType mediaType,
        string? excludeUserId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .Ratings.AsNoTracking()
            .Where(r =>
                r.MediaItem.TmdbId == tmdbId
                && r.MediaItem.MediaType == mediaType
                && (excludeUserId == null || r.UserId != excludeUserId)
            )
            .OrderByDescending(r => r.CreatedAt)
            .Select(RatingDto.Projection)
            .ToListAsync(cancellationToken);

    public static async Task<List<int>?> GetContainingListsAsync(
        this IWatchNetDbContext dbContext,
        string? userId,
        int tmdbId,
        MediaType mediaType,
        CancellationToken cancellationToken
    )
    {
        if (userId is null)
            return null;

        return await dbContext
            .UserLists.AsNoTracking()
            .Where(ul =>
                ul.UserId == userId
                && ul.Items.Any(li =>
                    li.MediaItem.TmdbId == tmdbId && li.MediaItem.MediaType == mediaType
                )
            )
            .Select(ul => ul.Id)
            .ToListAsync(cancellationToken);
    }
}
