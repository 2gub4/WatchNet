using WatchNet.Data.Entities;
using WatchNet.Data.Enums;

namespace WatchNet.Shared.Services;

public static class SystemUserListFactory
{
    public static IReadOnlyCollection<UserList> CreateForUser(string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var now = DateTime.UtcNow;

        return new List<UserList>
        {
            new() { UserId = userId, Name = "Favorites", Type = ListType.Favorites, CreatedAt = now },
            new() { UserId = userId, Name = "Watched", Type = ListType.Watched, CreatedAt = now },
            new() { UserId = userId, Name = "ToWatch", Type = ListType.ToWatch, CreatedAt = now },
            new() { UserId = userId, Name = "RatedMovies", Type = ListType.RatedMovies, CreatedAt = now }
        };
    }
}
