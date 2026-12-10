using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WatchNet.Data.Entities;

namespace WatchNet.Data;

public class WatchNetDbContext(DbContextOptions<WatchNetDbContext> options)
    : IdentityDbContext<WatchNetUser>(options),
        IWatchNetDbContext
{
    public DbSet<UserList> UserLists => Set<UserList>();
    public DbSet<ListItem> ListItems => Set<ListItem>();
    public DbSet<MediaItem> MediaItems => Set<MediaItem>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<RatingSubscore> RatingSubscores => Set<RatingSubscore>();
    public DbSet<UserLogin> UserLoginEvents => Set<UserLogin>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema(DbSchemas.Identity);

        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(WatchNetDbContext).Assembly);
    }
}
