using System.Linq.Expressions;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Users;

public record CurrentUserInfoDto(
    string Id,
    string UserName,
    string Email,
    bool EmailConfirmed,
    bool HasPassword,
    string? FullName,
    int? BirthYear,
    string? ProfilePicturePath,
    Gender Gender,
    Language PreferredLanguage,
    bool IsProfilePublic,
    bool SubscribesNewsletter
)
{
    public static readonly Expression<Func<WatchNetUser, CurrentUserInfoDto>> Projection =
        u => new CurrentUserInfoDto(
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
        );
}

