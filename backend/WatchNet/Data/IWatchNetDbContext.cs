using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WatchNet.Data.Entities;

namespace WatchNet.Data
{
    public interface IWatchNetDbContext
    {
        DbSet<UserList> UserLists { get; }
        DbSet<ListItem> ListItems { get; }
        DbSet<MediaItem> MediaItems { get; }
        DbSet<Rating> Ratings { get; }
        DbSet<RatingSubscore> RatingSubscores { get; }
        DbSet<UserLogin> UserLoginEvents { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
