namespace WatchNet.Shared.Services.Newsletters;

public interface INewsletterService
{
    Task SendMonthlyReleases(CancellationToken ct);

    Task SendMonthlySummary(CancellationToken ct);
}
