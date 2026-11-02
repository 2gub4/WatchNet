using WatchNet.Data.Enums;

namespace WatchNet.Data.Entities;

public class UserList
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public WatchNetUser User { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public ListType Type { get; set; } = ListType.Custom;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ListItem> Items { get; set; } = [];
}
