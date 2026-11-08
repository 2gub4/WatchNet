using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using System.Security.Claims;

using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Shared.ApiClients;
using WatchNet.Shared.ApiClients.OmdbApi;
using WatchNet.Shared.ApiClients.TmdbApi;

namespace WatchNet.Features;

public static class TestEndpoints
{
    public static void MapTestEndpoints(this WebApplication app)
    {
         var group = app.MapGroup("/api/test-endpoints");


        group.MapGet("/me", (ClaimsPrincipal user) =>
        {
            return Results.Ok(new
            {
                IsAuthenticated = user.Identity?.IsAuthenticated ?? false,
                UserId = user.FindFirstValue(ClaimTypes.NameIdentifier),
                UserName = user.Identity?.Name,
                Email = user.FindFirstValue(ClaimTypes.Email),
                Role = user.FindFirstValue(ClaimTypes.Role)
            });
        });

        group.MapGet("/movies/details/{id:int}",
            async (int id, HttpContext context, ITmdbClient tmdb, IOmdbClient omdb) =>
            {
                var movie = await tmdb.GetMediaDetailsAsync<TmdbMovieDto>(id, context.Request.GetLanguageFromRequest());

                if (movie is null) return Results.NotFound();

                var ratings = await omdb.GetRatingsAsync(movie.ImdbId);
                return Results.Ok(new
                {
                    Movie = movie,
                    Ratings = ratings,
                    CustomFields = new
                    {
                        movie.PolishReleaseDate,
                        movie.ProductionCompany,
                        movie.WatchProviders
                    }
                });
            }
        );

        group.MapGet("/tv-series/details/{id:int}",
            async (int id, HttpContext context, ITmdbClient tmdb, IOmdbClient omdb) =>
            {
                var tvShow = await tmdb.GetMediaDetailsAsync<TmdbTvSeriesDto>(id, context.Request.GetLanguageFromRequest());
                if (tvShow is null)
                    return Results.NotFound();

                var ratings = await omdb.GetRatingsAsync(tvShow.ImdbId);

                return Results.Ok(new
                {
                    TvShow = tvShow,
                    Ratings = ratings,
                    CustomFields = new
                    {
                        tvShow.ImdbId,
                        tvShow.ProductionCompany,
                        tvShow.WatchProviders,
                        tvShow.Network
                    }
                });
            }
        );

        group.MapGet("/people/details/{id:int}",
            async (int id, HttpContext context, ITmdbClient tmdb) =>
            {
                var person = await tmdb.GetMediaDetailsAsync<TmdbPersonDetailsDto>(id, context.Request.GetLanguageFromRequest());

                if (person is null) return Results.NotFound();

                return Results.Ok(person);
            }
        );

        group.MapGet("/user-lists/{username}",
            async (string username, WatchNetDbContext dbContext, UserManager<WatchNetUser> userManager) =>
            {
                var ownerId = await userManager.Users.Where(u => u.UserName == username).Select(u => u.Id).FirstOrDefaultAsync();

                var userListsResult = await dbContext.UserLists.Where(l => ownerId == l.UserId).Select(l => l.Name).ToListAsync();

                if (userListsResult is null || userListsResult.Count == 0) return Results.NotFound();

                return Results.Ok(userListsResult);
            }
        );

        group.MapGet("/search/multi/",
            async (string searchQuery, int? page, HttpContext context, ITmdbClient tmdbClient) =>
            {
                if (string.IsNullOrWhiteSpace(searchQuery)) return Results.BadRequest("No query input provided");

                int pageNumber = page ?? 1;

                if (pageNumber < 1) pageNumber = 1;

                if (pageNumber > 500) return Results.BadRequest("Maximum page number is 500.");

                var searchResults = await tmdbClient.GetSearchResultsPage(searchQuery, pageNumber, context.Request.GetLanguageFromRequest());

                if (searchResults is null) return Results.NotFound();

                if (searchResults.Results.Count == 0) return Results.Ok();

                return Results.Ok(searchResults);
            }
        );

        group.MapGet("/discover/{mediaType}",
            async (string mediaType, int? page, HttpContext context, ITmdbClient tmdbClient) =>
            {
                int pageNumber = page ?? 1;

                if (pageNumber < 1) pageNumber = 1;

                if (pageNumber > 500) return Results.BadRequest("Maximum page number is 500.");

                var discoverResults = await tmdbClient.GetDiscoverResultsPage(
                    mediaType, pageNumber, context.Request.GetLanguageFromRequest(), []
                );

                if (discoverResults is null) return Results.NotFound();

                if (discoverResults.Results.Count == 0) return Results.Ok();

                return Results.Ok(discoverResults);
            }
        );

    }
}
