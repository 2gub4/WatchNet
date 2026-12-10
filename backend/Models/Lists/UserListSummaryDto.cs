using System.Linq.Expressions;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;

namespace WatchNet.Models.Lists;

public record UserListSummaryDto(
    int Id,
    string Name,
    ListType Type,
    string Color,
    string? Description,
    DateTime CreationTime,
    bool IsPublic,
    int ItemCount
)
{
    public static readonly Expression<Func<UserList, UserListSummaryDto>> Projection =
        l => new UserListSummaryDto(
            l.Id,
            l.Name,
            l.Type,
            l.Color,
            l.Description,
            l.CreationTime,
            l.IsPublic,
            l.Items.Count
        );
}
