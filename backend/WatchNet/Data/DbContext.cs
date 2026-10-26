using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WatchNet.Models;

namespace WatchNet.Data;

public sealed class WatchNetDbContext(DbContextOptions<WatchNetDbContext> options) : IdentityDbContext<WatchNetUser>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<WatchNetUser>(entity =>
        {
        });

        builder.HasDefaultSchema("identity");
    }
}