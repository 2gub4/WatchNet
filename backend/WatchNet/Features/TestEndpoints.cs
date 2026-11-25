using System.ComponentModel;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Models;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Shared.ApiClients.OmdbApi;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Services.Email;
using WatchNet.Shared.Services.TmdbHandlers;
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
            async (int id, HttpContext context, ITmdbClient tmdb, IOmdbClient omdb) =>
            {
                var movie = await tmdb.GetMediaDetailsAsync<TmdbMovieDto>(
                    id,
                    context.Request.GetLanguageFromRequest()
                );

                if (movie is null)
                    return Results.NotFound();

                var ratings = await omdb.GetRatingsAsync(movie.ImdbId);
                return Results.Ok(new { Movie = movie, Ratings = ratings });
            }
        );

        group.MapGet(
            "/tv-series/details/{id:int}",
            async (int id, HttpContext context, ITmdbClient tmdb, IOmdbClient omdb) =>
            {
                var tvShow = await tmdb.GetMediaDetailsAsync<TmdbTvSeriesDto>(
                    id,
                    context.Request.GetLanguageFromRequest()
                );
                if (tvShow is null)
                    return Results.NotFound();

                var ratings = await omdb.GetRatingsAsync(tvShow.ImdbId);

                return Results.Ok(new { TvShow = tvShow, Ratings = ratings });
            }
        );

        group.MapGet(
            "/people/details/{id:int}",
            async (int id, HttpContext context, ITmdbClient tmdb) =>
            {
                var person = await tmdb.GetMediaDetailsAsync<TmdbPersonDto>(
                    id,
                    context.Request.GetLanguageFromRequest()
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
            async (string searchQuery, int? page, HttpContext context, ITmdbClient tmdbClient) =>
            {
                if (string.IsNullOrWhiteSpace(searchQuery))
                    return Results.BadRequest("No query input provided");

                var (pageNumber, error) = TmdbPagingPolicy.ParsePageNumber(page);

                if (error is not null)
                    return error;

                var searchResults = await tmdbClient.GetSearchResultsPage(
                    searchQuery,
                    pageNumber,
                    context.Request.GetLanguageFromRequest()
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
            async (string mediaType, int? page, HttpContext context, ITmdbClient tmdbClient) =>
            {
                var (pageNumber, error) = TmdbPagingPolicy.ParsePageNumber(page);

                if (error is not null)
                    return error;

                var discoverResults = await tmdbClient.GetDiscoverResultsPage(
                    mediaType,
                    pageNumber,
                    context.Request.GetLanguageFromRequest(),
                    []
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
                UserManager<WatchNetUser> userManager,
                CancellationToken ct
            ) =>
            {
                if (string.IsNullOrWhiteSpace(toAddress))
                    return Results.BadRequest("Provide an e-mail address or user name.");

                var watchNetUser = await userManager.FindByEmailAsync(toAddress);

                if (watchNetUser is null || string.IsNullOrEmpty(watchNetUser.Email))
                    return Results.NotFound($"No user with e-mail '{toAddress}' found.");

                var recipient = new EmailRecipient(
                    watchNetUser.Email,
                    watchNetUser.FullName?.Split()[0] ?? watchNetUser.UserName ?? "User: "
                );

                var lang = context.Request.GetLanguageFromRequest()[..2];

                try
                {
                    await (
                        template switch
                        {
                            EmailTemplate.Test => emailSender.SendTestAsync(recipient, lang, ct),
                            EmailTemplate.EmailConfirmation =>
                                emailSender.SendEmailConfirmationAsync(
                                    recipient,
                                    "482913",
                                    lang,
                                    ct
                                ),
                            EmailTemplate.PasswordReset => emailSender.SendPasswordResetAsync(
                                recipient,
                                "730145",
                                lang,
                                ct
                            ),
                            EmailTemplate.MonthlyReleases when watchNetUser.SubscribesNewsletter =>
                                /*emailSender function*/LogNewsletterPlaceholder(recipient),
                            EmailTemplate.MonthlySummary when watchNetUser.SubscribesNewsletter =>
                                /*emailSender function*/LogNewsletterPlaceholder(recipient),
                            _ => throw new ArgumentOutOfRangeException(nameof(template)),
                        }
                    );
                }
                catch (Exception e)
                {
                    return Results.InternalServerError(e.Message);
                }

                return Results.Ok($"e-mail '{template}' sent to {recipient.Address}");
            }
        );
    }

    //TEMPORARY
    private static Task LogNewsletterPlaceholder(EmailRecipient recipient)
    {
        Console.WriteLine($"User ({recipient.Name}, {recipient.Address}) received newsletter!");

        return Task.CompletedTask;
    }
}
