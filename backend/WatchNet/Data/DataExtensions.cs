using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WatchNet.Data.Entities;

namespace WatchNet.Data;

public static class DataExtensions
{
    public static void AddWatchNetDb(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration["Secrets:DbConnectionString"];

        builder.Services.AddDbContext</*IWatchNetDbContext,*/WatchNetDbContext>(options =>
        {
            options.UseNpgsql(connectionString,
                npgsqlOptions => npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorCodesToAdd: null
                )
            );
        });

        builder.Services.AddScoped<IWatchNetDbContext>(sp => sp.GetRequiredService<WatchNetDbContext>());

        builder.Services.AddIdentity<WatchNetUser, IdentityRole>()
            .AddEntityFrameworkStores<WatchNetDbContext>()
            .AddDefaultTokenProviders();
    }
}
