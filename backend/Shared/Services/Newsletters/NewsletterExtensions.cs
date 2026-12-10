using Hangfire;

namespace WatchNet.Shared.Services.Newsletters;

public static class NewsletterExtensions
{
    private static readonly RecurringJobOptions JobOptions = new() { TimeZone = TimeZoneInfo.Utc };

    private const string MonthlySummaryCron = "0 9 1 * *";
    private const string MonthlyReleasesCron = "15 9 1 * *";

    public static void AddNewsletterService(this IServiceCollection services)
    {
        services.AddScoped<INewsletterService, NewsletterService>();
    }

    public static void ScheduleRecurringJobs(this WebApplication app)
    {
        var manager = app.Services.GetRequiredService<IRecurringJobManager>();

        manager.AddOrUpdate<INewsletterService>(
            "monthly-summary",
            service => service.SendMonthlySummary(CancellationToken.None),
            MonthlySummaryCron,
            JobOptions
        );

        manager.AddOrUpdate<INewsletterService>(
            "monthly-releases",
            service => service.SendMonthlyReleases(CancellationToken.None),
            MonthlyReleasesCron,
            JobOptions
        );
    }
}
