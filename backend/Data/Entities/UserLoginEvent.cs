using WatchNet.Data.Enums;

namespace WatchNet.Data.Entities;

public class UserLogin
{
    public long Id { get; set; }

    public LoginMethod Method { get; set; } = LoginMethod.Credentials;

    public string UserId { get; set; } = string.Empty;
    public WatchNetUser User { get; set; } = null!;

    public DateTime LoginTime { get; set; } = DateTime.UtcNow;
}
