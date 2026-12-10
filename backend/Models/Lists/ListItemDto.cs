using System.Linq.Expressions;
using WatchNet.Data.Entities;

namespace WatchNet.Models.Lists;

public record ListItemDto(int UserListId, int MediaItemId)
{
    public static readonly Expression<Func<ListItem, ListItemDto>> Projection =
        i => new ListItemDto(i.UserListId, i.MediaItemId);

    public ListItem ToEntity() =>
        new()
        {
            UserListId = UserListId,
            MediaItemId = MediaItemId,
            AddedAt = DateTime.UtcNow,
        };
}
