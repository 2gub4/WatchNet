using WatchNet.Data.Enums;
using WatchNet.Shared.Utilities;

namespace WatchNet.Data.Entities;

public class UserList
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public WatchNetUser User { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public ListType Type { get; set; } = ListType.Custom;

    public string Color { get; set; } = ListColors.Default;

    public string? Description { get; set; } = null;

    public DateTime CreationTime { get; set; } = DateTime.UtcNow;

    public bool IsPublic { get; set; } = false;

    public ICollection<ListItem> Items { get; set; } = [];
}
