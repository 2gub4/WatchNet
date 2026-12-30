using System.Linq.Expressions;
using WatchNet.Data.Entities;
using WatchNet.Models.Lists;
using WatchNet.Models.Ratings;

namespace WatchNet.Models.Users;

public sealed record UserProfileTarget(
    string Id,
    string UserName,
    string? FullName,
    string? ProfilePicturePath,
    bool IsProfilePublic
)
{
    public static readonly Expression<Func<WatchNetUser, UserProfileTarget>> Projection =
        u => new UserProfileTarget(
            u.Id,
            u.UserName!,
            u.FullName,
            u.ProfilePicturePath,
            u.IsProfilePublic
        );
}

public record UserProfileDto(
    string UserName,
    string? FullName,
    string? ProfilePicturePath,
    bool IsOwner,
    bool IsProfilePublic,
    bool IsPrivateView,
    UserStatsDto? Stats,
    List<RatingDto>? LatestRatings,
    List<UserListSummaryDto>? Lists
)
{
    public static UserProfileDto CreatePrivateView(
        string userName,
        string? profilePicturePath
    ) =>
        new(
            UserName: userName,
            FullName: null,
            ProfilePicturePath: profilePicturePath,
            IsOwner: false,
            IsProfilePublic: false,
            IsPrivateView: true,
            Stats: null,
            LatestRatings: null,
            Lists: null
        );
}
