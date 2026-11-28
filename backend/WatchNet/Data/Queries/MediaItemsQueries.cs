using Microsoft.EntityFrameworkCore;
using WatchNet.Data.Enums;
using WatchNet.Models.Media;

namespace WatchNet.Data.Queries;

public enum MediaItemStatus
{
    Created,
    AlreadyExists,
}

public static class MediaItemsQueries
{
    public static async Task<MediaItemStatus> EnsureMediaItemExistsAsync(
        this IWatchNetDbContext dbContext,
        MediaItemDto mediaItemDto,
        CancellationToken cancellationToken
    )
    {
        var exists = await dbContext.MediaItemExistsAsync(
            mediaItemDto.MediaType,
            mediaItemDto.TmdbId,
            cancellationToken
        );

        if (exists)
            return MediaItemStatus.AlreadyExists;

        dbContext.MediaItems.Add(mediaItemDto.ToEntity());

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return MediaItemStatus.Created;
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            dbContext.ChangeTracker.Clear();
            return MediaItemStatus.AlreadyExists;
        }
    }

    public static async Task<int> GetOrCreateMediaItemIdAsync(
        this IWatchNetDbContext dbContext,
        MediaItemDto mediaItemDto,
        CancellationToken cancellationToken
    )
    {
        var existingId = await dbContext.FindMediaItemIdAsync(
            mediaItemDto.MediaType,
            mediaItemDto.TmdbId,
            cancellationToken
        );

        if (existingId.HasValue)
            return existingId.Value;

        var entity = mediaItemDto.ToEntity();
        dbContext.MediaItems.Add(entity);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            dbContext.ChangeTracker.Clear();

            return (
                await dbContext.FindMediaItemIdAsync(
                    mediaItemDto.MediaType,
                    mediaItemDto.TmdbId,
                    cancellationToken
                )
            )!.Value;
        }
    }

    public static Task<bool> MediaItemExistsAsync(
        this IWatchNetDbContext dbContext,
        MediaType mediaType,
        int tmdbId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .MediaItems.AsNoTracking()
            .AnyAsync(m => m.TmdbId == tmdbId && m.MediaType == mediaType, cancellationToken);

    public static Task<int?> FindMediaItemIdAsync(
        this IWatchNetDbContext dbContext,
        MediaType mediaType,
        int tmdbId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .MediaItems.AsNoTracking()
            .Where(m => m.TmdbId == tmdbId && m.MediaType == mediaType)
            .Select(m => (int?)m.Id)
            .FirstOrDefaultAsync(cancellationToken);
}
