using Microsoft.EntityFrameworkCore;
using WatchNet.Models.Users;

namespace WatchNet.Data.Queries;

public static class UserQueries
{
    public static async Task<CurrentUserInfoDto?> GetCurrentUserAsync(
        this IWatchNetDbContext dbContext,
        string? userId,
        CancellationToken ct = default
    )
    {
        if (string.IsNullOrWhiteSpace(userId))
            return null;

        return await dbContext
            .Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(CurrentUserInfoDto.Projection)
            .FirstOrDefaultAsync(ct);
    }

    public static async Task<UserStatsDto?> GetUserStatsAsync(
        this IWatchNetDbContext dbContext,
        string? userId,
        bool onlyPublicLists = false,
        CancellationToken ct = default
    )
    {
        if (string.IsNullOrWhiteSpace(userId))
            return null;

        return await dbContext
            .Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(onlyPublicLists ? UserStatsDto.PublicProjection : UserStatsDto.Projection)
            .FirstOrDefaultAsync(ct);
    }
}

