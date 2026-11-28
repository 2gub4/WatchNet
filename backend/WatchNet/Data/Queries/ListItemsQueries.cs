using Microsoft.EntityFrameworkCore;
using WatchNet.Data.Enums;
using WatchNet.Models.Lists;
using WatchNet.Models.Media;

namespace WatchNet.Data.Queries;

public enum ListItemStatus
{
    Added,
    Removed,
    ListNotFound,
    MediaNotFound,
    NotFound,
    AlreadyInList,
    AlreadyWatched,
    CannotModifyList,
}

public static class ListItemsQueries
{
    public static Task<ListItemStatus> AddItemToListAsync(
        this IWatchNetDbContext dbContext,
        MediaItemDto mediaItemDto,
        int listId,
        string userId,
        CancellationToken cancellationToken
    ) =>
        dbContext.AddItemToListAsync(
            userId,
            listId,
            mediaItemDto.MediaType,
            mediaItemDto.TmdbId,
            cancellationToken,
            mediaItemDto
        );

    public static async Task<ListItemStatus> AddItemToListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        MediaType mediaType,
        int tmdbId,
        CancellationToken cancellationToken,
        MediaItemDto? mediaItemDto = null
    )
    {
        var listType = await dbContext.GetUserListTypeAsync(userId, listId, cancellationToken);

        if (listType is null)
            return ListItemStatus.ListNotFound;

        if (listType == ListType.Rated)
            return ListItemStatus.CannotModifyList;

        var mediaItemId = await dbContext.FindMediaItemIdAsync(
            mediaType,
            tmdbId,
            cancellationToken
        );

        if (mediaItemId.HasValue)
        {
            if (listType == ListType.ToWatch)
            {
                var conflictingType = await dbContext
                    .ListItems.AsNoTracking()
                    .Where(li =>
                        li.MediaItemId == mediaItemId.Value
                        && li.UserList.UserId == userId
                        && (li.UserListId == listId || li.UserList.Type == ListType.Watched)
                    )
                    .OrderByDescending(li => li.UserList.Type == ListType.Watched)
                    .Select(li => (ListType?)li.UserList.Type)
                    .FirstOrDefaultAsync(cancellationToken);

                if (conflictingType == ListType.Watched)
                    return ListItemStatus.AlreadyWatched;

                if (conflictingType == ListType.ToWatch)
                    return ListItemStatus.AlreadyInList;
            }
            else if (
                await dbContext.ListItemExistsAsync(listId, mediaItemId.Value, cancellationToken)
            )
            {
                return ListItemStatus.AlreadyInList;
            }
        }
        else if (listType == ListType.ToWatch && mediaItemDto is not null)
        {
            mediaItemId = await dbContext.GetOrCreateMediaItemIdAsync(
                mediaItemDto,
                cancellationToken
            );
        }
        else
        {
            return ListItemStatus.MediaNotFound;
        }

        try
        {
            if (listType == ListType.Watched)
            {
                return await dbContext.ExecuteInTransactionAsync(
                    async ct =>
                    {
                        dbContext.ListItems.Add(
                            new ListItemDto(listId, mediaItemId.Value).ToEntity()
                        );
                        await dbContext.SaveChangesAsync(ct);

                        await dbContext.RemoveMediaFromSystemListAsync(
                            userId,
                            ListType.ToWatch,
                            mediaItemId.Value,
                            ct
                        );

                        return ListItemStatus.Added;
                    },
                    cancellationToken
                );
            }

            dbContext.ListItems.Add(new ListItemDto(listId, mediaItemId.Value).ToEntity());
            await dbContext.SaveChangesAsync(cancellationToken);

            return ListItemStatus.Added;
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            dbContext.ChangeTracker.Clear();
            return ListItemStatus.AlreadyInList;
        }
    }

    public static async Task<ListItemStatus> RemoveItemFromListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        MediaType type,
        int tmdbId,
        CancellationToken cancellationToken
    )
    {
        var deleted = await dbContext
            .ListItems.Where(li =>
                li.UserListId == listId
                && li.UserList.UserId == userId
                && li.UserList.Type != ListType.Rated
                && li.MediaItem.MediaType == type
                && li.MediaItem.TmdbId == tmdbId
            )
            .ExecuteDeleteAsync(cancellationToken);

        if (deleted > 0)
            return ListItemStatus.Removed;

        var listType = await dbContext.GetUserListTypeAsync(userId, listId, cancellationToken);

        return listType == ListType.Rated
            ? ListItemStatus.CannotModifyList
            : ListItemStatus.NotFound;
    }

    public static async Task<int?> PrepareRatingListsSyncAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int mediaItemId,
        CancellationToken cancellationToken
    )
    {
        var systemLists = await dbContext
            .UserLists.AsNoTracking()
            .Where(l =>
                l.UserId == userId
                && (
                    l.Type == ListType.Rated
                    || l.Type == ListType.Watched
                    || l.Type == ListType.ToWatch
                )
            )
            .Select(l => new
            {
                l.Id,
                l.Type,
                ContainsMedia = l.Items.Any(li => li.MediaItemId == mediaItemId),
            })
            .ToListAsync(cancellationToken);

        foreach (var list in systemLists)
        {
            if (
                (list.Type == ListType.Rated || list.Type == ListType.Watched)
                && !list.ContainsMedia
            )
            {
                dbContext.ListItems.Add(new ListItemDto(list.Id, mediaItemId).ToEntity());
            }
        }

        return systemLists.FirstOrDefault(l => l.Type == ListType.ToWatch && l.ContainsMedia)?.Id;
    }

    public static Task<int> RemoveMediaFromSystemListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        ListType listType,
        int mediaItemId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .ListItems.Where(li =>
                li.UserList.UserId == userId
                && li.UserList.Type == listType
                && li.MediaItemId == mediaItemId
            )
            .ExecuteDeleteAsync(cancellationToken);

    public static Task<int> RemoveMediaFromSystemListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        ListType listType,
        MediaType mediaType,
        int tmdbId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .ListItems.Where(li =>
                li.UserList.UserId == userId
                && li.UserList.Type == listType
                && li.MediaItem.MediaType == mediaType
                && li.MediaItem.TmdbId == tmdbId
            )
            .ExecuteDeleteAsync(cancellationToken);

    public static Task<bool> ListItemExistsAsync(
        this IWatchNetDbContext dbContext,
        int listId,
        int mediaItemId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .ListItems.AsNoTracking()
            .AnyAsync(
                li => li.UserListId == listId && li.MediaItemId == mediaItemId,
                cancellationToken
            );
}
