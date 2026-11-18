using Hangfire;
using Hangfire.PostgreSql;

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

        services.AddOptions<TemplateOptions>()
            .Bind(config.GetSection(TemplateOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IEmailMessageBuilder, EmailMessageBuilder>();
        services.AddScoped<IEmailSender, EmailSender>();
    }

    public static void AddHangfire(this WebApplicationBuilder builder)
    {
        builder.Services.AddHangfire(config =>
            config.UsePostgreSqlStorage(options =>
                options.UseNpgsqlConnection(
                    builder.Configuration["Secrets:DbConnectionString"]
                ))
            );

        builder.Services.AddHangfireServer();

    }

}
