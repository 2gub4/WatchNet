using Microsoft.AspNetCore.Identity;
using WatchNet.Data.Enums;

namespace WatchNet.Data.Entities;

public class WatchNetUser : IdentityUser
{
    [ProtectedPersonalData]
    public string? FullName { get; set; }

    public int? BirthYear { get; set; }

    public string? ProfilePicturePath { get; set; }

    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

    public Gender Gender { get; set; } = Gender.NotSpecified;

    public bool SubscribesNewsletter { get; set; } = false;

    public bool IsProfilePublic { get; set; } = false;

    public Language PreferredLanguage { get; set; } = Language.Polish;

    public ICollection<UserList> Lists { get; set; } = [];
    public ICollection<Rating> Ratings { get; set; } = [];
    public ICollection<UserLogin> LoginHistory { get; set; } = [];
}
