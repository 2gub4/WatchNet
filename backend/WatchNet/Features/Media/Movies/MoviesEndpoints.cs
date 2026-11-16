using Microsoft.EntityFrameworkCore;
using WatchNet.Data;
using WatchNet.Data.Enums;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Models.Media;
using WatchNet.Shared.ApiClients;
using WatchNet.Shared.ApiClients.OmdbApi;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Services;

namespace WatchNet.Features.Media.Movies;

public static class MoviesEndpoints
{
    public static void MapMoviesEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
            "/movie/details/{id:int}",
            TmdbMediaEndpointsHandler.CreateMediaDetailsHandler<TmdbMovieDto>()
        );

        app.MapGet(
                "movie/{id:int}",
                async (
                    int id,
                    HttpContext context,
                    ITmdbClient tmdbClient,
                    IOmdbClient omdbClient,
                    IWatchNetDbContext dbContext /*, IMediaProfileService profileServie*/
                    ,
                    CancellationToken cancellationToken
                ) =>
                {
                    var movie = await tmdbClient.GetMediaDetailsAsync<TmdbMovieDto>(
                        id,
                        context.Request.GetLanguageFromRequest()
                    );

                    if (movie is null)
                        return Results.NotFound();

                    var externalRatings = await omdbClient.GetRatingsAsync(movie.ImdbId);

                    var usersRatings = await dbContext
                        .Ratings.AsNoTracking()
                        .Where(r =>
                            r.MediaItem.TmdbId == movie.TmdbId
                            && r.MediaItem.MediaType == MediaType.Movie
                        )
                        .Include(r => r.Subscores)
                        .OrderByDescending(r => r.CreatedAt)
                        .ToListAsync(cancellationToken);

                    // potrzebna referencja do właściciela zapytania  zautoryzowanego użytkownika, bo to stan jego list jest potrzebny
                    //var containingLists = await dbContext.UserLists
                    //    .AsNoTracking()
                    //    .Where(ul => ul.Items.Any(li => li.MediaItem.TmdbId == movie.TmdbId
                    //            && li.MediaItem.MediaType == MediaType.Movie)
                    //    ).ToListAsync(cancellationToken);

                    return Results.Ok(
                        new MediaProfile<TmdbMovieDto>(movie)
                        {
                            OmdbRatings = externalRatings,
                            WatchNetRatings = usersRatings,
                            ContainingLists = /*containingLists*/
                            [],
                        }
                    );
                }
            )
            .WithName("GetMovieProfile");

        var movies = app.MapGroup("/movies");

        movies.MapGet(
            "/now_playing",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                "movie",
                TmdbMoviesLists.NowPlaying
            )
        );

        movies.MapGet(
            "/popular",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                "movie",
                TmdbMoviesLists.Popular
            )
        );
        movies.MapGet(
            "/top_rated",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                "movie",
                TmdbMoviesLists.TopRated
            )
        );
        movies.MapGet(
            "/upcoming",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                "movie",
                TmdbMoviesLists.Upcoming
            )
        );
    }
}
