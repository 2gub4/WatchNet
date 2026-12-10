using Microsoft.EntityFrameworkCore;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Models;

namespace WatchNet.Data.Queries;

public static class UserEventsQueries
{
    public static async Task CreateUserLoginEventAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        LoginMethod method,
        CancellationToken ct = default
    )
    {
        dbContext.UserLoginEvents.Add(
            new UserLogin { 
                UserId = userId, 
                LoginTime = DateTime.UtcNow ,
                Method = method
            }
        );

        await dbContext.SaveChangesAsync(ct);
    }

    public static Task<List<UserLoginDto>> GetUserLoginEventsAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken ct = default
    ) =>
        dbContext
            .UserLoginEvents.AsNoTracking()
            .Where(e => e.UserId == userId && e.LoginTime >= fromUtc && e.LoginTime < toUtc)
            .OrderByDescending(e => e.LoginTime)
            .Select(UserLoginDto.Projection)
            .ToListAsync(ct);
}
