using Microsoft.EntityFrameworkCore;

namespace WatchNet.Data;

public static class DataExtensions
{
    public static void AddWatchNetDb(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration["Secrets:DbConnectionString"];

        builder.Services.AddDbContext<WatchNetDbContext>(
            options => {
                options.UseNpgsql(connectionString);
            }
        );
    }
}
