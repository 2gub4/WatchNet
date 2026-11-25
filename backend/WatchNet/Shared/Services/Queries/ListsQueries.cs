using Microsoft.EntityFrameworkCore;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Models.Lists;
using WatchNet.Shared.Helpers;
using WatchNet.Shared.Utilities;

namespace WatchNet.Shared.Services.Queries;

public enum UpdateUserListStatus
{
    Updated,
    NotFound,
    CannotModify,
    NameAlreadyExists,
}

public record UpdateUserListResult(
    UpdateUserListStatus Status,
    UserListSummaryDto? List = null
);

public enum DeleteUserListStatus
{
    Deleted,
    NotFound,
    CannotDelete,
}

public static class ListsQueries
{
    public static Task<List<UserListSummaryDto>> GetUserListsAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .UserLists.AsNoTracking()
            .Where(l => l.UserId == userId)
            .OrderBy(l => l.Type == ListType.Custom ? 1 : 0)
            .ThenBy(l => l.Type)
            .ThenByDescending(l => l.CreationTime)
            .Select(UserListSummaryDto.Projection)
            .ToListAsync(cancellationToken);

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

    public static Task<UserListSummaryDto> CreateUserListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        string name,
        string? description,
        string? color,
        CancellationToken cancellationToken
    ) =>
        dbContext.ExecuteInTransactionAsync(
            async ct =>
            {
                var existingNames = await dbContext
                    .UserLists.AsNoTracking()
                    .Where(ul => ul.UserId == userId && ul.Name.StartsWith(name))
                    .Select(ul => ul.Name)
                    .ToListAsync(ct);

                var finalName = DuplicatedListNamesHandler.ResolveUniqueName(
                    name,
                    existingNames
                );

                var list = new UserList
                {
                    UserId = userId,
                    Name = finalName,
                    Type = ListType.Custom,
                    Color = NormalizeColor(color),
                    Description = NormalizeDescription(description),
                    CreationTime = DateTime.UtcNow,
                };

                dbContext.UserLists.Add(list);
                await dbContext.SaveChangesAsync(ct);

                return new UserListSummaryDto(
                    list.Id,
                    list.Name,
                    list.Type,
                    list.Color,
                    list.Description,
                    list.CreationTime,
                    list.IsPublic,
                    ItemCount: 0
                );
            },
            cancellationToken
        );

    public static Task<UpdateUserListResult> UpdateUserListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        string? name,
        string? description,
        string? color,
        CancellationToken cancellationToken
    ) =>
        dbContext.ExecuteInTransactionAsync(
            async ct =>
            {
                var list = await FindUserListAsync(dbContext, userId, listId, ct);

                if (list is null)
                    return new UpdateUserListResult(UpdateUserListStatus.NotFound);

                if (list.Type != ListType.Custom)
                    return new UpdateUserListResult(UpdateUserListStatus.CannotModify);

                if (name is not null)
                {
                    var nameConflict = await dbContext
                        .UserLists.AsNoTracking()
                        .AnyAsync(
                            l =>
                                l.UserId == userId
                                && l.Id != listId
                                && l.Name.ToLower().Equals(name.ToLower()),
                            ct
                        );

                    if (nameConflict)
                        return new UpdateUserListResult(UpdateUserListStatus.NameAlreadyExists);

                    list.Name = name;
                }

                if (!string.IsNullOrWhiteSpace(description))
                    list.Description = description.Trim();

                if (!string.IsNullOrWhiteSpace(color))
                    list.Color = color.Trim().ToUpperInvariant();

                if (string.IsNullOrWhiteSpace(list.Color))
                    list.Color = ListColors.Default;

                await dbContext.SaveChangesAsync(ct);

                var dto = await GetUserListSummaryByIdAsync(dbContext, list.Id, ct);
                return new UpdateUserListResult(UpdateUserListStatus.Updated, dto);
            },
            cancellationToken
        );

    public static Task<DeleteUserListStatus> DeleteUserListAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int listId,
        CancellationToken cancellationToken
    ) =>
        dbContext.ExecuteInTransactionAsync(
            async ct =>
            {
                var list = await FindUserListAsync(dbContext, userId, listId, ct);

                if (list is null)
                    return DeleteUserListStatus.NotFound;

                if (list.Type != ListType.Custom)
                    return DeleteUserListStatus.CannotDelete;

                dbContext.UserLists.Remove(list);
                await dbContext.SaveChangesAsync(ct);

                return DeleteUserListStatus.Deleted;
            },
            cancellationToken
        );

    private static Task<UserList?> FindUserListAsync(
        IWatchNetDbContext dbContext,
        string userId,
        int listId,
        CancellationToken cancellationToken
    ) =>
        dbContext.UserLists.FirstOrDefaultAsync(
            l => l.Id == listId && l.UserId == userId,
            cancellationToken
        );

    private static Task<UserListSummaryDto> GetUserListSummaryByIdAsync(
        IWatchNetDbContext dbContext,
        int listId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .UserLists.AsNoTracking()
            .Where(l => l.Id == listId)
            .Select(UserListSummaryDto.Projection)
            .FirstAsync(cancellationToken);

    private static string NormalizeColor(string? color) =>
        string.IsNullOrWhiteSpace(color) ? ListColors.Default : color.Trim().ToUpperInvariant();

    private static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();
}
