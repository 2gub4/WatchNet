using System.Linq.Expressions;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Lists;

public record UserListDetailsDto(
    int Id,
    string Name,
    ListType Type,
    string Color,
    string? Description,
    DateTime CreationTime,
    bool IsPublic,
    List<ListItemDto> Items
)
{
    public static readonly Expression<Func<UserList, UserListDetailsDto>> Projection =
        l => new UserListDetailsDto(
            l.Id,
            l.Name,
            l.Type,
            l.Color,
            l.Description,
            l.CreationTime,
            l.IsPublic,
            l.Items.OrderByDescending(i => i.AddedAt)
                .Select(i => new ListItemDto(
                    i.Id,
                    i.MediaItemId,
                    i.MediaItem.TmdbId,
                    i.MediaItem.Title,
                    i.MediaItem.PosterPath,
                    i.MediaItem.MediaType,
                    i.AddedAt
                ))
                .ToList()
        );
}
