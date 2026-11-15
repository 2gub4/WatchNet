using WatchNet.Data.Entities;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Models.Dtos.Omdb;
using WatchNet.Models.Dtos;

namespace WatchNet.Models.Media;

public class MediaProfile<TMediaDetails>
{
    public MediaProfile(TMediaDetails details)
    {
        Details = details;
    }

    public TMediaDetails Details { get; init; }

    public OmdbRatingsDto? OmdbRatings { get; init; } = default;

    public List<Rating> WatchNetRatings { get; init; } = [];

    public List<UserList> ContainingLists { get; init; } = [];
}
