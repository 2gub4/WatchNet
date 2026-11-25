using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace WatchNet.Data;

public static class DataExtensions
{
    public static IHostApplicationBuilder AddWatchNetDb(this IHostApplicationBuilder builder)
    {
        builder
            .Services.AddOptions<DatabaseOptions>()
            .Bind(builder.Configuration.GetSection(DatabaseOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        builder.Services.AddDbContext<WatchNetDbContext>(
            (serviceProvider, options) =>
            {
                var dbOptions = serviceProvider
                    .GetRequiredService<IOptions<DatabaseOptions>>()
                    .Value;

                options.UseNpgsql(
                    dbOptions.DbConnectionString,
                    npgsqlOptions =>
                        npgsqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 3,
                            maxRetryDelay: TimeSpan.FromSeconds(5),
                            errorCodesToAdd: null
                        )
                );
            }
        );

        builder.Services.AddScoped<IWatchNetDbContext>(sp =>
            sp.GetRequiredService<WatchNetDbContext>()
        );

        return builder;
    }
}
