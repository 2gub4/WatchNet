using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.Options;
using WatchNet.Data;

namespace WatchNet.Shared.Services.Email;

public static class HangfireExtensions
{
    public static void AddHangfire(this WebApplicationBuilder builder)
    {
        builder.Services.AddHangfire(
            (serviceProvider, config) =>
            {
                config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180);

                config.UseSimpleAssemblyNameTypeSerializer();

                config.UseRecommendedSerializerSettings();

                var dbOptions = serviceProvider
                    .GetRequiredService<IOptions<DatabaseOptions>>()
                    .Value;

                config.UsePostgreSqlStorage(
                    options => options.UseNpgsqlConnection(dbOptions.DbConnectionString),
                    new PostgreSqlStorageOptions { SchemaName = DbSchemas.Hangfire }
                );
            }
        );

        builder.Services.AddHangfireServer(options => options.WorkerCount = 2);
    }
}
