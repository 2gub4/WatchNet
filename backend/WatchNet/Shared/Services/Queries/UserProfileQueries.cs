using Microsoft.EntityFrameworkCore;
using WatchNet.Data;
using WatchNet.Models.Lists;
using WatchNet.Models.Ratings;

namespace WatchNet.Shared.Services.Queries;

public static class UserProfileQueries
{
    // public static async Task<List<UserListSummaryDto>?> GetUserProfilePublicListsAsync(
    //   this IWatchNetDbContext dbContext,
    //   string? username,
    //   CancellationToken cancellationToken
    // )
    // {

    // }

    public static async Task<List<RatingDto>?> GetUserProfileRatingsAsync(
        this IWatchNetDbContext dbContext,
        string? username,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(username))
            return null;

        var ratings = await dbContext
            .Ratings.AsNoTracking()
            .Where(r => r.User.UserName == username)
            .OrderByDescending(r => r.CreatedAt)
            .Select(RatingDto.Projection)
            .ToListAsync(cancellationToken);

        return ratings.Count == 0 ? null : ratings;
    }
}
