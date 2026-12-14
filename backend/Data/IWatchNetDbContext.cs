using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;
using WatchNet.Data.Entities;

namespace WatchNet.Data
{
    public interface IWatchNetDbContext
    {
        DbSet<WatchNetUser> Users { get; }
        DbSet<UserList> UserLists { get; }
        DbSet<ListItem> ListItems { get; }
        DbSet<MediaItem> MediaItems { get; }
        DbSet<Rating> Ratings { get; }
        DbSet<RatingSubscore> RatingSubscores { get; }
        DbSet<UserLogin> UserLoginEvents { get; }

        DatabaseFacade Database { get; }
        ChangeTracker ChangeTracker { get; }

        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
