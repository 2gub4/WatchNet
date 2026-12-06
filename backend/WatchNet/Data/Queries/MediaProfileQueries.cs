using Microsoft.EntityFrameworkCore;
using WatchNet.Data.Enums;
using WatchNet.Models.Ratings;

namespace WatchNet.Data.Queries;

public static class MediaProfileQueries
{
    public static async Task<RatingDto?> GetUserRatingAsync(
        this IWatchNetDbContext dbContext,
        string? userId,
        int tmdbId,
        MediaType mediaType,
        CancellationToken ct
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
            .FirstOrDefaultAsync(ct);
    }

    public static Task<List<RatingDto>> GetMediaRatingsAsync(
        this IWatchNetDbContext dbContext,
        int tmdbId,
        MediaType mediaType,
        string? excludeUserId,
        CancellationToken ct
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
            .ToListAsync(ct);

    public static async Task<List<int>?> GetContainingListsAsync(
        this IWatchNetDbContext dbContext,
        string? userId,
        int tmdbId,
        MediaType mediaType,
        CancellationToken ct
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
            .ToListAsync(ct);
    }
}
