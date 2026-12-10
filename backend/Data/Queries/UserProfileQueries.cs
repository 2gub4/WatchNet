using Microsoft.EntityFrameworkCore;
using WatchNet.Models.Lists;
using WatchNet.Models.Ratings;

namespace WatchNet.Data.Queries;

public static class UserProfileQueries
{
    public static async Task<List<UserListSummaryDto>?> GetUserPublicListsAsync(
        this IWatchNetDbContext dbContext,
        string? username,
        CancellationToken ct
    )
    {
        if (string.IsNullOrWhiteSpace(username))
            return null;

        var lists = await dbContext.GetUserListsAsync(
            l => l.User.UserName == username,
            ct,
            onlyPublic: true
        );

        return lists.Count == 0 ? null : lists;
    }

    public static async Task<List<RatingDto>?> GetUserProfileRatingsAsync(
        this IWatchNetDbContext dbContext,
        string? username,
        CancellationToken ct
    )
    {
        if (string.IsNullOrWhiteSpace(username))
            return null;

        var ratings = await dbContext
            .Ratings.AsNoTracking()
            .Where(r => r.User.UserName == username && r.User.IsProfilePublic)
            .OrderByDescending(r => r.CreatedAt)
            .Select(RatingDto.Projection)
            .ToListAsync(ct);

        return ratings.Count == 0 ? null : ratings;
    }
}
