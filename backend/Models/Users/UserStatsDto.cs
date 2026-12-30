using System.Linq.Expressions;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Users;

public record UserStatsDto(
    DateTime RegistrationDate,
    int TotalSignIns,
    int SharedRatings,
    int ListsCount,
    int TotalFavourites,
    int MoviesWatched,
    int TvSeriesWatched
)
{
    public static readonly Expression<Func<WatchNetUser, UserStatsDto>> Projection =
        u => new UserStatsDto(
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
        );

    public static readonly Expression<Func<WatchNetUser, UserStatsDto>> PublicProjection =
        u => new UserStatsDto(
            u.RegistrationDate,
            u.LoginHistory.Count,
            u.Ratings.Count,
            u.Lists.Count(l => l.IsPublic),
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
        );
}

