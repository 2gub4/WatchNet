using Microsoft.EntityFrameworkCore;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Models.Lists;

namespace WatchNet.Data.Queries;

public enum UserListStatus
{
    Created,
    Updated,
    Deleted,
    NotFound,
    CannotModify,
    NameAlreadyExists,
    CannotDelete,
}

public static class ListsQueries
{
    public static Task<List<UserListSummaryDto>> GetUserListsAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        bool onlyPublic = false,
        int? take = null,
        CancellationToken ct = default
    )
    {
        IQueryable<UserList> query = dbContext
            .UserLists.AsNoTracking()
            .Where(l => l.UserId == userId);

        if (onlyPublic)
            query = query.Where(l => l.IsPublic);

        IQueryable<UserList> orderedQuery = query
            .OrderBy(l => l.Type == ListType.Custom ? 1 : 0)
            .ThenBy(l => l.Type)
            .ThenByDescending(l => l.CreationTime);

        if (take.HasValue)
            orderedQuery = orderedQuery.Take(take.Value);

        return orderedQuery
            .Select(UserListSummaryDto.Projection)
            .ToListAsync(ct);
    }

    public static Task<UserListDetailsDto?> GetUserListDetailsAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        bool onlyPublic = false,
        CancellationToken ct = default
    )
    {
        IQueryable<UserList> query = dbContext
            .UserLists.AsNoTracking()
            .Where(l => l.Id == listId && l.UserId == userId);

        if (onlyPublic)
            query = query.Where(l => l.IsPublic);

        return query
            .Select(UserListDetailsDto.Projection)
            .FirstOrDefaultAsync(ct);
    }

    public static async Task<(UserListStatus Status, UserListSummaryDto? List)> CreateUserListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        CreateUserListDto listDto,
        CancellationToken ct
    )
    {
        var trimmedName = listDto.Name.Trim();

        var existingNames = await dbContext
            .UserLists.AsNoTracking()
            .Where(ul => ul.UserId == userId && ul.Name.ToLower().StartsWith(trimmedName.ToLower()))
            .Select(ul => ul.Name)
            .ToListAsync(ct);

        var finalName = UserListNamePolicy.ResolveUniqueName(trimmedName, existingNames);
        var entity = listDto.ToEntity(userId, finalName);

        dbContext.UserLists.Add(entity);

        try
        {
            await dbContext.SaveChangesAsync(ct);

            var createdList = new UserListSummaryDto(
                entity.Id,
                entity.Name,
                entity.Type,
                entity.Color,
                entity.Description,
                entity.CreationTime,
                entity.IsPublic,
                ItemCount: 0
            );

            return (UserListStatus.Created, createdList);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            dbContext.ChangeTracker.Clear();
            return (UserListStatus.NameAlreadyExists, null);
        }
    }

    public static async Task<(UserListStatus Status, UserListSummaryDto? List)> UpdateUserListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        UpdateUserListDto listDto,
        CancellationToken ct
    )
    {
        var list = await dbContext.FindUserListByIdAsync(userId, listId, ct);

        if (list is null)
            return (UserListStatus.NotFound, null);

        var hasNameChange = !string.IsNullOrWhiteSpace(listDto.Name);
        var hasColorChange = !string.IsNullOrWhiteSpace(listDto.Color);
        var hasDescriptionChange = listDto.Description is not null;

        var modifiesCustomOnlyFields = hasNameChange || hasDescriptionChange || hasColorChange;

        if (
            list.Type != ListType.Custom
            && (modifiesCustomOnlyFields || !listDto.IsPublic.HasValue)
        )
            return (UserListStatus.CannotModify, null);

        if (hasNameChange)
        {
            var trimmedName = listDto.Name!.Trim();

            var nameConflict = await dbContext
                .UserLists.AsNoTracking()
                .AnyAsync(
                    l =>
                        l.UserId == userId
                        && l.Id != listId
                        && l.Name.ToLower().Equals(trimmedName.ToLower()),
                    ct
                );

            if (nameConflict)
                return (UserListStatus.NameAlreadyExists, null);

            list.Name = trimmedName;
        }

        if (hasDescriptionChange)
            list.Description = CreateUserListDto.NormalizeDescription(listDto.Description);

        if (hasColorChange)
            list.Color = CreateUserListDto.NormalizeColor(listDto.Color);

        if (listDto.IsPublic.HasValue)
            list.IsPublic = listDto.IsPublic.Value;

        try
        {
            await dbContext.SaveChangesAsync(ct);

            var itemCount = await dbContext
                .ListItems.AsNoTracking()
                .CountAsync(li => li.UserListId == list.Id, ct);

            var updatedList = new UserListSummaryDto(
                list.Id,
                list.Name,
                list.Type,
                list.Color,
                list.Description,
                list.CreationTime,
                list.IsPublic,
                itemCount
            );

            return (UserListStatus.Updated, updatedList);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            dbContext.ChangeTracker.Clear();
            return (UserListStatus.NameAlreadyExists, null);
        }
    }

    public static async Task<UserListStatus> DeleteUserListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        CancellationToken ct
    )
    {
        var deleted = await dbContext
            .UserLists.Where(l => l.Id == listId && l.UserId == userId && l.Type == ListType.Custom)
            .ExecuteDeleteAsync(ct);

        if (deleted > 0)
            return UserListStatus.Deleted;

        var exists = await dbContext.UserListExistsAsync(userId, listId, ct);

        return exists ? UserListStatus.CannotDelete : UserListStatus.NotFound;
    }

    public static Task<bool> UserListExistsAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        CancellationToken ct
    ) => dbContext.UserLists.AsNoTracking().AnyAsync(l => l.Id == listId && l.UserId == userId, ct);

    public static Task<ListType?> GetUserListTypeAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        CancellationToken ct
    ) =>
        dbContext
            .UserLists.AsNoTracking()
            .Where(l => l.Id == listId && l.UserId == userId)
            .Select(l => (ListType?)l.Type)
            .FirstOrDefaultAsync(ct);

    public static Task<int?> FindUserListIdByTypeAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        ListType listType,
        CancellationToken ct
    ) =>
        dbContext
            .UserLists.AsNoTracking()
            .Where(l => l.UserId == userId && l.Type == listType)
            .Select(l => (int?)l.Id)
            .FirstOrDefaultAsync(ct);

    public static Task<UserList?> FindUserListByIdAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        CancellationToken ct
    ) => dbContext.UserLists.FirstOrDefaultAsync(l => l.Id == listId && l.UserId == userId, ct);
}
