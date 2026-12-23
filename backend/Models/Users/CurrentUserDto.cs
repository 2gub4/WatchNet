using System.Linq.Expressions;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Users;

public record CurrentUserDto(CurrentUserInfoDto UserInfo, UserStatsDto Stats)
{
    public static readonly Expression<Func<WatchNetUser, CurrentUserDto>> Projection =
        u => new CurrentUserDto(
            new CurrentUserInfoDto(
                u.Id,
                u.UserName!,
                u.Email!,
                u.EmailConfirmed,
                u.PasswordHash != null,
                u.FullName,
                u.BirthYear,
                u.ProfilePicturePath,
                u.Gender,
                u.PreferredLanguage,
                u.IsProfilePublic,
                u.SubscribesNewsletter
            ),
            new UserStatsDto(
                u.RegistrationDate,
                u.LoginHistory.Count,
                u.Ratings.Count,
                u.Lists.Count,
                u.Lists
                    .Where(l => l.Type == ListType.Favorites)
                    .SelectMany(l => l.Items)
                    .Count(),
                u.Lists
                    .Where(l => l.Type == ListType.Watched)
                    .SelectMany(l => l.Items)
                    .Count(li => li.MediaItem.MediaType == MediaType.Movie),
                u.Lists
                    .Where(l => l.Type == ListType.Watched)
                    .SelectMany(l => l.Items)
                    .Count(li => li.MediaItem.MediaType == MediaType.TvSeries)
            )
        );
}

