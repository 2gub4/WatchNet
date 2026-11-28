using System.Linq.Expressions;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Models.Media;

namespace WatchNet.Models.Lists;

public record UserListDetailsDto(
    int Id,
    string Name,
    ListType Type,
    string Color,
    string? Description,
    DateTime CreationTime,
    bool IsPublic,
    List<MediaItemDto> Items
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
            l.Items.AsQueryable()
                .OrderByDescending(i => i.AddedAt)
                .Select(i => i.MediaItem)
                .Select(MediaItemDto.Projection)
                .ToList()
        );
}
