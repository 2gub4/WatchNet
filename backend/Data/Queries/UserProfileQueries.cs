using Microsoft.EntityFrameworkCore;
using WatchNet.Models.Users;

namespace WatchNet.Data.Queries;

public static class UserProfileQueries
{
    public const int ShowcasePreviewLimit = 5;

    public static async Task<UserProfileTarget?> GetUserProfileTargetAsync(
        this IWatchNetDbContext dbContext,
        string? username,
        CancellationToken ct = default
    )
    {
        if (string.IsNullOrWhiteSpace(username))
            return null;

        var normalizedUsername = username.Trim().ToUpperInvariant();

        return await dbContext
            .Users.AsNoTracking()
            .Where(u => u.NormalizedUserName == normalizedUsername)
            .Select(UserProfileTarget.Projection)
            .FirstOrDefaultAsync(ct);
    }

    public static async Task<UserProfileDto?> GetUserProfileAsync(
        this IWatchNetDbContext dbContext,
        UserProfileTarget target,
        bool isOwner,
        CancellationToken ct = default
    )
    {
        if (!isOwner && !target.IsProfilePublic)
            return UserProfileDto.CreatePrivateView(target.UserName, target.ProfilePicturePath);

        var onlyPublic = !isOwner;

        var stats = await dbContext.GetUserStatsAsync(target.Id, onlyPublic, ct);
        if (stats is null)
            return null;

        var latestRatings = await dbContext.GetUserRatingsAsync(
            target.Id,
            take: ShowcasePreviewLimit,
            ct: ct
        );

        var lists = await dbContext.GetUserListsAsync(
            target.Id,
            onlyPublic: onlyPublic,
            take: ShowcasePreviewLimit,
            ct: ct
        );

        return new UserProfileDto(
            UserName: target.UserName,
            FullName: target.FullName,
            ProfilePicturePath: target.ProfilePicturePath,
            IsOwner: isOwner,
            IsProfilePublic: target.IsProfilePublic,
            IsPrivateView: false,
            Stats: stats,
            LatestRatings: latestRatings,
            Lists: lists
        );
    }
}
