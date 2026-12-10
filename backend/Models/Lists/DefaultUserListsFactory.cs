using WatchNet.Data.Entities;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Lists;

public static class DefaultUserListsFactory
{
    public static IReadOnlyCollection<UserList> CreateForUser(string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var now = DateTime.UtcNow;

        return
        [
            new UserList
            {
                UserId = userId,
                Name = "Favorites",
                Type = ListType.Favorites,
                Color = ListColors.Default, //lub ustalony czerwony
                Description = "Your favorite movies and tv shows!",
                CreationTime = now,
            },
            new UserList
            {
                UserId = userId,
                Name = "Watched",
                Type = ListType.Watched,
                Color = ListColors.Default, //lub ustalony szarozielony
                Description = "Movies and tv shows you have watched!",
                CreationTime = now,
            },
            new UserList
            {
                UserId = userId,
                Name = "To Watch",
                Type = ListType.ToWatch,
                Color = ListColors.Default, //lub ustalony zielony
                Description = "Movies and tv shows you want to watch!",
                CreationTime = now,
            },
            new UserList
            {
                UserId = userId,
                Name = "Rated",
                Type = ListType.Rated,
                Color = ListColors.Default, //lub ustalony odcień żółtego
                Description = "Movies and tv shows you've shared your opinion about!",
                CreationTime = now,
            },
        ];
    }
}
