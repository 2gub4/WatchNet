using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WatchNet.Data.Entities;

namespace WatchNet.Data;

public static class DataExtensions
{
    public static IHostApplicationBuilder AddWatchNetDb(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration["Secrets:DbConnectionString"];

        builder.Services.AddDbContext<WatchNetDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        builder.Services.AddIdentity<WatchNetUser, IdentityRole>()
            .AddEntityFrameworkStores<WatchNetDbContext>()
            .AddDefaultTokenProviders();

        return builder;
    }
}
