using Microsoft.EntityFrameworkCore;
using WatchNet.Data;
using WatchNet.Data.Enums;
using WatchNet.Models.Ratings;

namespace WatchNet.Shared.Services;

public static class MediaProfileQueries
{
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
