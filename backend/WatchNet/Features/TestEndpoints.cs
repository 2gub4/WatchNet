using System.ComponentModel;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Data.Queries;
using WatchNet.Features.Media.TmdbHandlers;
using WatchNet.Models;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Models.Newsletters;
using WatchNet.Shared.ApiClients.OmdbApi;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Services.Email;
using WatchNet.Shared.Utilities;

namespace WatchNet.Features;

public static class TestEndpoints
{
    public static void MapTestEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/test-endpoints");

        group.MapGet("/me", (ClaimsPrincipal user) =>
        {
            return Results.Ok(
                new
                {
                    IsAuthenticated = user.Identity?.IsAuthenticated ?? false,
                    UserId = user.FindFirstValue(ClaimTypes.NameIdentifier),
                    UserName = user.Identity?.Name,
                    Email = user.FindFirstValue(ClaimTypes.Email),
                    Role = user.FindFirstValue(ClaimTypes.Role),
                }
            );
        });

        group.MapGet(
            "/movies/details/{id:int}",
            async (
                int id,
                HttpContext context,
                ITmdbClient tmdb,
                IOmdbClient omdb,
                CancellationToken ct
            ) =>
            {
                var movie = await tmdb.GetMediaDetailsAsync<TmdbMovieDto>(
                    id,
                    context.Request.GetLanguageFromRequest(),
                    ct
                );

                if (movie is null)
                    return Results.NotFound();

                var ratings = await omdb.GetRatingsAsync(movie.ImdbId, ct);
                return Results.Ok(new { Movie = movie, Ratings = ratings });
            }
        );

        group.MapGet(
            "/tv-series/details/{id:int}",
            async (
                int id,
                HttpContext context,
                ITmdbClient tmdb,
                IOmdbClient omdb,
                CancellationToken ct
            ) =>
            {
                var tvShow = await tmdb.GetMediaDetailsAsync<TmdbTvSeriesDto>(
                    id,
                    context.Request.GetLanguageFromRequest(),
                    ct
                );
                if (tvShow is null)
                    return Results.NotFound();

                var ratings = await omdb.GetRatingsAsync(tvShow.ImdbId, ct);

                return Results.Ok(new { TvShow = tvShow, Ratings = ratings });
            }
        );

        group.MapGet(
            "/people/details/{id:int}",
            async (int id, HttpContext context, ITmdbClient tmdb, CancellationToken ct) =>
            {
                var person = await tmdb.GetMediaDetailsAsync<TmdbPersonDto>(
                    id,
                    context.Request.GetLanguageFromRequest(),
                    ct
                );

                if (person is null)
                    return Results.NotFound();

                return Results.Ok(person);
            }
        );

        group
            .MapGet(
                "/user-lists/",
                async (
                    ClaimsPrincipal claimsPrincipal,
                    WatchNetDbContext dbContext,
                    UserManager<WatchNetUser> userManager
                ) =>
                {
                    var requester = claimsPrincipal
                        .Claims.FirstOrDefault(c =>
                            c.Type == ClaimTypes.NameIdentifier
                            || c.Type == JwtRegisteredClaimNames.Sub
                        )
                        ?.Value;

                    var userListsResult = await dbContext
                        .UserLists.Where(l => requester == l.UserId)
                        .Select(l => new { l.Name, l.Id })
                        .ToListAsync();

                    if (userListsResult is null || userListsResult.Count == 0)
                        return Results.NotFound();

                    return Results.Ok(userListsResult);
                }
            )
            .RequireAuthorization();

        group.MapGet(
            "/search/multi/",
            async (
                string searchQuery,
                int? page,
                HttpContext context,
                ITmdbClient tmdbClient,
                CancellationToken ct
            ) =>
            {
                if (string.IsNullOrWhiteSpace(searchQuery))
                    return Results.BadRequest("No query input provided");

                var (pageNumber, error) = TmdbPagingPolicy.ParsePageNumber(page);

                if (error is not null)
                    return error;

                var searchResults = await tmdbClient.GetSearchResultsPage(
                    searchQuery,
                    pageNumber,
                    context.Request.GetLanguageFromRequest(),
                    ct
                );

                if (searchResults is null)
                    return Results.NotFound();

                if (searchResults.Results.Count == 0)
                    return Results.Ok();

                return Results.Ok(searchResults);
            }
        );

        group.MapGet(
            "/discover/{mediaType}",
            async (
                string mediaType,
                int? page,
                HttpContext context,
                ITmdbClient tmdbClient,
                CancellationToken ct
            ) =>
            {
                if (!MediaTypeParser.TryParse(mediaType, out var parsedMediaType))
                    return Results.BadRequest("Wrong media type provided");

                var (pageNumber, error) = TmdbPagingPolicy.ParsePageNumber(page);

                if (error is not null)
                    return error;

                var discoverResults = await tmdbClient.GetDiscoverResultsPage(
                    parsedMediaType,
                    pageNumber,
                    context.Request.GetLanguageFromRequest(),
                    [],
                    ct
                );

                return PagedResultsHandler.GetPagedHttpResult(discoverResults);
            }
        );

        group.MapGet(
            "/email-message/{template}",
            async (
                HttpContext context,
                EmailTemplate template,
                [Description("E-mail address or user name of a registered user")] string toAddress,
                IEmailSender emailSender,
                ITmdbClient tmdbClient,
                IWatchNetDbContext dbContext,
                UserManager<WatchNetUser> userManager,
                CancellationToken ct
            ) =>
            {
                if (string.IsNullOrWhiteSpace(toAddress))
                    return Results.BadRequest("Provide an e-mail address or user name.");

                var watchNetUser = await userManager.FindByEmailAsync(toAddress);

                if (watchNetUser is null || string.IsNullOrEmpty(watchNetUser.Email))
                    return Results.NotFound($"No user with e-mail '{toAddress}' found.");

                if (
                    template is (EmailTemplate.MonthlyReleases or EmailTemplate.MonthlySummary)
                    && !watchNetUser.SubscribesNewsletter
                )
                    return Results.BadRequest(
                        $"User '{toAddress}' is not subscribed to newsletters."
                    );

                var recipient = new EmailRecipient(
                    watchNetUser.Email,
                    watchNetUser.FullName?.Split()[0] ?? watchNetUser.UserName ?? "User: "
                );

                var lang = context.Request.GetLanguageFromRequest();

                try
                {
                    switch (template)
                    {
                        case EmailTemplate.Test:
                            await emailSender.SendTestAsync(recipient, lang, ct);
                            break;
                        case EmailTemplate.EmailConfirmation:
                            await emailSender.SendEmailConfirmationAsync(
                                recipient,
                                $"{context.Request.Scheme}://{context.Request.Host}/auth/email-confirmation?uid={watchNetUser.Id}&token=sample-confirmation-token",
                                lang,
                                ct
                            );
                            break;
                        case EmailTemplate.PasswordReset:
                            await emailSender.SendPasswordResetAsync(
                                recipient,
                                $"{context.Request.Scheme}://{context.Request.Host}/auth/password/reset?uid={watchNetUser.Id}&token=sample-reset-token",
                                lang,
                                ct
                            );
                            break;
                        case EmailTemplate.AccountActivated:
                            await emailSender.SendAccountActivatedAsync(recipient, lang, ct);
                            break;
                        case EmailTemplate.PasswordChanged:
                            await emailSender.SendPasswordChangedAsync(recipient, lang, ct);
                            break;
                        case EmailTemplate.MonthlyReleases:
                        {
                            var fromDate = DateOnly.FromDateTime(DateTime.UtcNow);
                            var toDate = fromDate.AddMonths(1);
                            var upcomingMovies = await tmdbClient.GetUpcomingMediaAsync(
                                Data.Enums.MediaType.Movie,
                                fromDate,
                                toDate,
                                lang,
                                maxCount: 8,
                                ct
                            );
                            var upcomingTv = await tmdbClient.GetUpcomingMediaAsync(
                                Data.Enums.MediaType.TvSeries,
                                fromDate,
                                toDate,
                                lang,
                                maxCount: 8,
                                ct
                            );
                            var localMovies = await tmdbClient.GetUpcomingLocalMediaAsync(
                                Data.Enums.MediaType.Movie,
                                fromDate,
                                toDate,
                                lang,
                                maxCount: 2,
                                upcomingMovies.Select(m => m.TmdbId).ToHashSet(),
                                ct
                            );
                            var localTv = await tmdbClient.GetUpcomingLocalMediaAsync(
                                Data.Enums.MediaType.TvSeries,
                                fromDate,
                                toDate,
                                lang,
                                maxCount: 2,
                                upcomingTv.Select(tv => tv.TmdbId).ToHashSet(),
                                ct
                            );
                            var releasesDto = new UpcomingReleasesDto(
                                new UpcomingTv(upcomingTv),
                                new UpcomingMovies(upcomingMovies),
                                new UpcomingLocal(localMovies, localTv),
                                fromDate
                            );
                            await emailSender.SendMonthlyReleasesAsync(
                                recipient,
                                releasesDto,
                                lang,
                                ct
                            );
                            break;
                        }
                        case EmailTemplate.MonthlySummary:
                        {
                            var now = DateTime.UtcNow;
                            var logins = await dbContext.GetUserLoginEventsAsync(
                                watchNetUser.Id,
                                now.AddMonths(-1),
                                now,
                                ct
                            );
                            if (logins.Count == 0)
                                return Results.Ok(
                                    $"Skipped e-mail '{template}' for {recipient.Address}: no login activity in the last month."
                                );

                            await emailSender.SendMonthlySummaryAsync(
                                recipient,
                                new MonthlySummaryDto(logins),
                                lang,
                                ct
                            );
                            break;
                        }
                        default:
                            throw new ArgumentOutOfRangeException(nameof(template));
                    }
                }
                catch (Exception e)
                {
                    return Results.InternalServerError(e.Message);
                }

                return Results.Ok($"e-mail '{template}' sent to {recipient.Address}");
            }
        );
    }
}
