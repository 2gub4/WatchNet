using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using WatchNet.Models;

namespace WatchNet.Data;

public static class DataExtensions
{
    public static void AddWatchNetDb(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration["Secrets:DbConnectionString"];

        builder.Services.AddDbContext<WatchNetDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        builder.Services.AddIdentity<WatchNetUser, IdentityRole>()
            .AddEntityFrameworkStores<WatchNetDbContext>()
            .AddDefaultTokenProviders();
    }
}
