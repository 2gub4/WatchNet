namespace WatchNet.Data.Entities;

public class UserLogin
{
    public long Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public WatchNetUser User { get; set; } = null!;

    public DateTime LoginTime { get; set; } = DateTime.UtcNow;
}
