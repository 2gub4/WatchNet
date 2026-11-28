using System.Linq.Expressions;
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
        CancellationToken cancellationToken,
        bool onlyPublic = false
    ) => dbContext.GetUserListsAsync(l => l.UserId == userId, cancellationToken, onlyPublic);

    public static Task<List<UserListSummaryDto>> GetUserListsAsync(
        this IWatchNetDbContext dbContext,
        Expression<Func<UserList, bool>> filter,
        CancellationToken cancellationToken,
        bool onlyPublic = false
    )
    {
        var query = dbContext.UserLists.AsNoTracking().Where(filter);

        if (onlyPublic)
            query = query.Where(l => l.IsPublic);

        return query
            .OrderBy(l => l.Type == ListType.Custom ? 1 : 0)
            .ThenBy(l => l.Type)
            .ThenByDescending(l => l.CreationTime)
            .Select(UserListSummaryDto.Projection)
            .ToListAsync(cancellationToken);
    }

    public static Task<UserListDetailsDto?> GetUserListDetailsAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .UserLists.AsNoTracking()
            .Where(l => l.Id == listId && l.UserId == userId)
            .Select(UserListDetailsDto.Projection)
            .FirstOrDefaultAsync(cancellationToken);

    public static async Task<UserListStatus> CreateUserListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        CreateUserListDto listDto,
        CancellationToken cancellationToken
    )
    {
        var trimmedName = listDto.Name.Trim();

        var existingNames = await dbContext
            .UserLists.AsNoTracking()
            .Where(ul => ul.UserId == userId && ul.Name.ToLower().StartsWith(trimmedName.ToLower()))
            .Select(ul => ul.Name)
            .ToListAsync(cancellationToken);

        var finalName = UserListNamePolicy.ResolveUniqueName(trimmedName, existingNames);

        dbContext.UserLists.Add(listDto.ToEntity(userId, finalName));

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return UserListStatus.Created;
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            dbContext.ChangeTracker.Clear();
            return UserListStatus.NameAlreadyExists;
        }
    }

    public static async Task<UserListStatus> UpdateUserListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        UpdateUserListDto listDto,
        CancellationToken cancellationToken
    )
    {
        var list = await dbContext.FindUserListByIdAsync(userId, listId, cancellationToken);

        if (list is null)
            return UserListStatus.NotFound;

        var hasNameChange = !string.IsNullOrWhiteSpace(listDto.Name);
        var hasColorChange = !string.IsNullOrWhiteSpace(listDto.Color);
        var hasDescriptionChange = listDto.Description is not null;

        var modifiesCustomOnlyFields = hasNameChange || hasDescriptionChange || hasColorChange;

        if (
            list.Type != ListType.Custom
            && (modifiesCustomOnlyFields || !listDto.IsPublic.HasValue)
        )
            return UserListStatus.CannotModify;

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
                    cancellationToken
                );

            if (nameConflict)
                return UserListStatus.NameAlreadyExists;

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
            await dbContext.SaveChangesAsync(cancellationToken);
            return UserListStatus.Updated;
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            dbContext.ChangeTracker.Clear();
            return UserListStatus.NameAlreadyExists;
        }
    }

    public static async Task<UserListStatus> DeleteUserListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        CancellationToken cancellationToken
    )
    {
        var deleted = await dbContext
            .UserLists.Where(l => l.Id == listId && l.UserId == userId && l.Type == ListType.Custom)
            .ExecuteDeleteAsync(cancellationToken);

        if (deleted > 0)
            return UserListStatus.Deleted;

        var exists = await dbContext.UserListExistsAsync(userId, listId, cancellationToken);

        return exists ? UserListStatus.CannotDelete : UserListStatus.NotFound;
    }

    public static Task<bool> UserListExistsAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .UserLists.AsNoTracking()
            .AnyAsync(l => l.Id == listId && l.UserId == userId, cancellationToken);

    public static Task<ListType?> GetUserListTypeAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .UserLists.AsNoTracking()
            .Where(l => l.Id == listId && l.UserId == userId)
            .Select(l => (ListType?)l.Type)
            .FirstOrDefaultAsync(cancellationToken);

    public static Task<int?> FindUserListIdByTypeAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        ListType listType,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .UserLists.AsNoTracking()
            .Where(l => l.UserId == userId && l.Type == listType)
            .Select(l => (int?)l.Id)
            .FirstOrDefaultAsync(cancellationToken);

    public static Task<UserList?> FindUserListByIdAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        CancellationToken cancellationToken
    ) =>
        dbContext.UserLists.FirstOrDefaultAsync(
            l => l.Id == listId && l.UserId == userId,
            cancellationToken
        );
}
