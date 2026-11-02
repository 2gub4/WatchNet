namespace WatchNet.Data.Entities;

public class ListItem
{
    public int Id { get; set; }

    public int UserListId { get; set; }
    public UserList UserList { get; set; } = null!;

    public int MediaItemId { get; set; }
    public MediaItem MediaItem { get; set; } = null!;

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
