using Microsoft.EntityFrameworkCore;
using WatchNet.Data.Entities;
using WatchNet.Models;

namespace WatchNet.Data.Queries;

public static class UserEventsQueries
{
    public static async Task CreateUserLoginEventAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        CancellationToken cancellationToken = default
    )
    {
        dbContext.UserLoginEvents.Add(
            new UserLogin { UserId = userId, LoginTime = DateTime.UtcNow }
        );

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public static Task<List<UserLoginDto>> GetUserLoginEventsAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken cancellationToken = default
    ) =>
        dbContext
            .UserLoginEvents.AsNoTracking()
            .Where(e => e.UserId == userId && e.LoginTime >= fromUtc && e.LoginTime < toUtc)
            .OrderByDescending(e => e.LoginTime)
            .Select(UserLoginDto.Projection)
            .ToListAsync(cancellationToken);
}
