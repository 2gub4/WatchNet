using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.Options;
using WatchNet.Data;

namespace WatchNet.Shared.Services.Email;

public static class EmailServiceExtensions
{
    public static void AddEmailServices(this IServiceCollection services, IConfiguration config)
    {
        services
            .AddOptions<SmtpOptions>()
            .Bind(config.GetSection(SmtpOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<TemplateOptions>()
            .Bind(config.GetSection(TemplateOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IEmailMessageBuilder, EmailMessageBuilder>();
        services.AddScoped<IEmailSender, EmailSender>();
    }

    public static void AddHangfire(this WebApplicationBuilder builder)
    {
        builder.Services.AddHangfire(
            (serviceProvider, config) =>
            {
                var dbOptions = serviceProvider
                    .GetRequiredService<IOptions<DatabaseOptions>>()
                    .Value;

                config.UsePostgreSqlStorage(options =>
                    options.UseNpgsqlConnection(dbOptions.DbConnectionString)
                );
            }
        );

        builder.Services.AddHangfireServer();
    }
}
