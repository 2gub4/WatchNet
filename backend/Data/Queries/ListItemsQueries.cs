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
    public static Task<(ListItemStatus Status, MediaItemDto? Item)> AddItemToListAsync(
        this IWatchNetDbContext dbContext,
        MediaItemDto mediaItemDto,
        int listId,
        string userId,
        CancellationToken ct
    ) =>
        dbContext.AddItemToListAsync(
            userId,
            listId,
            mediaItemDto.MediaType,
            mediaItemDto.TmdbId,
            ct,
            mediaItemDto
        );

    public static async Task<(ListItemStatus Status, MediaItemDto? Item)> AddItemToListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        MediaType mediaType,
        int tmdbId,
        CancellationToken ct,
        MediaItemDto? mediaItemDto = null
    )
    {
        var listType = await dbContext.GetUserListTypeAsync(userId, listId, ct);

        if (listType is null)
            return (ListItemStatus.ListNotFound, null);

        if (listType == ListType.Rated)
            return (ListItemStatus.CannotModifyList, null);

        var mediaItemId = await dbContext.FindMediaItemIdAsync(mediaType, tmdbId, ct);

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
                    .FirstOrDefaultAsync(ct);

                if (conflictingType == ListType.Watched)
                    return (ListItemStatus.AlreadyWatched, null);

                if (conflictingType == ListType.ToWatch)
                    return (ListItemStatus.AlreadyInList, null);
            }
            else if (await dbContext.ListItemExistsAsync(listId, mediaItemId.Value, ct))
            {
                return (ListItemStatus.AlreadyInList, null);
            }
        }
        else if (listType == ListType.ToWatch && mediaItemDto is not null)
        {
            mediaItemId = await dbContext.GetOrCreateMediaItemIdAsync(mediaItemDto, ct);
        }
        else
        {
            return (ListItemStatus.MediaNotFound, null);
        }

        try
        {
            if (listType == ListType.Watched)
            {
                await dbContext.ExecuteInTransactionAsync(
                    async innerCt =>
                    {
                        dbContext.ListItems.Add(
                            new ListItemDto(listId, mediaItemId.Value).ToEntity()
                        );
                        await dbContext.SaveChangesAsync(innerCt);

                        await dbContext.RemoveMediaFromSystemListAsync(
                            userId,
                            ListType.ToWatch,
                            mediaItemId.Value,
                            innerCt
                        );
                    },
                    ct
                );
            }
            else
            {
                dbContext.ListItems.Add(new ListItemDto(listId, mediaItemId.Value).ToEntity());
                await dbContext.SaveChangesAsync(ct);
            }

            var addedItem = await dbContext
                .MediaItems.AsNoTracking()
                .Where(m => m.Id == mediaItemId.Value)
                .Select(MediaItemDto.Projection)
                .FirstOrDefaultAsync(ct);

            return (ListItemStatus.Added, addedItem);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            dbContext.ChangeTracker.Clear();
            return (ListItemStatus.AlreadyInList, null);
        }
    }

    public static async Task<ListItemStatus> RemoveItemFromListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        MediaType type,
        int tmdbId,
        CancellationToken ct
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
            .ExecuteDeleteAsync(ct);

        if (deleted > 0)
            return ListItemStatus.Removed;

        var listType = await dbContext.GetUserListTypeAsync(userId, listId, ct);

        return listType == ListType.Rated
            ? ListItemStatus.CannotModifyList
            : ListItemStatus.NotFound;
    }

    public static async Task<int?> PrepareRatingListsSyncAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int mediaItemId,
        CancellationToken ct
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
            .ToListAsync(ct);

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
        CancellationToken ct
    ) =>
        dbContext
            .ListItems.Where(li =>
                li.UserList.UserId == userId
                && li.UserList.Type == listType
                && li.MediaItemId == mediaItemId
            )
            .ExecuteDeleteAsync(ct);

    public static Task<int> RemoveMediaFromSystemListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        ListType listType,
        MediaType mediaType,
        int tmdbId,
        CancellationToken ct
    ) =>
        dbContext
            .ListItems.Where(li =>
                li.UserList.UserId == userId
                && li.UserList.Type == listType
                && li.MediaItem.MediaType == mediaType
                && li.MediaItem.TmdbId == tmdbId
            )
            .ExecuteDeleteAsync(ct);

    public static Task<bool> ListItemExistsAsync(
        this IWatchNetDbContext dbContext,
        int listId,
        int mediaItemId,
        CancellationToken ct
    ) =>
        dbContext
            .ListItems.AsNoTracking()
            .AnyAsync(li => li.UserListId == listId && li.MediaItemId == mediaItemId, ct);
}
