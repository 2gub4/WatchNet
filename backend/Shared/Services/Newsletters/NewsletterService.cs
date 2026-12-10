using Hangfire;
using Microsoft.EntityFrameworkCore;
using WatchNet.Data;
using WatchNet.Data.Enums;
using WatchNet.Models;
using WatchNet.Models.Newsletters;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Services.Email;

namespace WatchNet.Shared.Services.Newsletters;

public class NewsletterService(
    IBackgroundJobClient backgroundJobClient,
    ITmdbClient tmdbClient,
    WatchNetDbContext dbContext
) : INewsletterService
{
    internal sealed record Subscriber(
        string UserId,
        EmailRecipient Identifiers,
        Language PreferredLanguage
    );

    private readonly IBackgroundJobClient _backgroundJobClient = backgroundJobClient;
    private readonly ITmdbClient _tmdbClient = tmdbClient;
    private readonly WatchNetDbContext _dbContext = dbContext;

    public async Task SendMonthlyReleases(CancellationToken ct)
    {
        var recipients = await GetSubscribers(ct);

        if (recipients.Count == 0)
            return;

        var startDate = DateOnly.FromDateTime(DateTime.UtcNow);
        var endDate = startDate.AddMonths(1);

        var releasesByLanguage = new Dictionary<Language, UpcomingReleasesDto>();

        foreach (var language in recipients.Select(r => r.PreferredLanguage).Distinct())
        {
            var langCode = language.ToLangString();

            var upcomingMoviesTask = _tmdbClient.GetUpcomingMediaAsync(
                MediaType.Movie,
                startDate,
                endDate,
                langCode,
                maxCount: 8,
                ct
            );

            var upcomingTvTask = _tmdbClient.GetUpcomingMediaAsync(
                MediaType.TvSeries,
                startDate,
                endDate,
                langCode,
                maxCount: 8,
                ct
            );

            await Task.WhenAll(upcomingMoviesTask, upcomingTvTask);

            var upcomingMovies = upcomingMoviesTask.Result;
            var upcomingTv = upcomingTvTask.Result;

            var excludedMovieIds = upcomingMovies.Select(m => m.TmdbId).ToHashSet();
            var excludedTvIds = upcomingTv.Select(tv => tv.TmdbId).ToHashSet();

            var localMoviesTask = _tmdbClient.GetUpcomingLocalMediaAsync(
                MediaType.Movie,
                startDate,
                endDate,
                langCode,
                maxCount: 2,
                excludeTmdbIds: excludedMovieIds,
                ct
            );

            var localTvTask = _tmdbClient.GetUpcomingLocalMediaAsync(
                MediaType.TvSeries,
                startDate,
                endDate,
                langCode,
                maxCount: 2,
                excludeTmdbIds: excludedTvIds,
                ct
            );

            await Task.WhenAll(localMoviesTask, localTvTask);

            releasesByLanguage[language] = new UpcomingReleasesDto(
                new UpcomingTv(upcomingTv),
                new UpcomingMovies(upcomingMovies),
                new UpcomingLocal(localMoviesTask.Result, localTvTask.Result),
                startDate
            );
        }

        foreach (var recipient in recipients)
        {
            var releasesDto = releasesByLanguage[recipient.PreferredLanguage];
            var langCode = recipient.PreferredLanguage.ToLangString();

            _backgroundJobClient.Enqueue<IEmailSender>(sender =>
                sender.SendMonthlyReleasesAsync(
                    recipient.Identifiers,
                    releasesDto,
                    langCode,
                    CancellationToken.None
                )
            );
        }
    }

    public async Task SendMonthlySummary(CancellationToken ct)
    {
        var recipients = await GetSubscribers(ct);

        if (recipients.Count == 0)
            return;

        var now = DateTime.UtcNow;
        var currentMonthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var previousMonthStart = currentMonthStart.AddMonths(-1);

        var subscriberIds = recipients.Select(r => r.UserId).ToList();

        var loginsHistory = await _dbContext
            .UserLoginEvents.AsNoTracking()
            .Where(e =>
                subscriberIds.Contains(e.UserId)
                && e.LoginTime >= previousMonthStart
                && e.LoginTime < currentMonthStart
            )
            .OrderByDescending(e => e.LoginTime)
            .Select(UserLoginDto.Projection)
            .ToListAsync(ct);

        if (loginsHistory.Count == 0)
            return;

        var loginsByUser = loginsHistory.ToLookup(login => login.UserId);

        foreach (var recipient in recipients)
        {
            List<UserLoginDto> userLogins = [.. loginsByUser[recipient.UserId]];

            if (userLogins.Count == 0)
                continue;

            var summaryDto = new MonthlySummaryDto(userLogins);
            var langCode = recipient.PreferredLanguage.ToLangString();

            _backgroundJobClient.Enqueue<IEmailSender>(sender =>
                sender.SendMonthlySummaryAsync(
                    recipient.Identifiers,
                    summaryDto,
                    langCode,
                    CancellationToken.None
                )
            );
        }
    }

    private async Task<List<Subscriber>> GetSubscribers(CancellationToken ct) =>
        await _dbContext
            .Users.AsNoTracking()
            .Where(u => u.Email != null && u.EmailConfirmed && u.SubscribesNewsletter)
            .Select(u => new Subscriber(
                u.Id,
                new EmailRecipient(u.Email!, u.UserName!),
                u.PreferredLanguage
            ))
            .ToListAsync(ct);
}
