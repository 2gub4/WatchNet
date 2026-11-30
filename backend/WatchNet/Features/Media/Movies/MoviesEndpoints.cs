using WatchNet.Data.Enums;
using WatchNet.Features.Media.TmdbHandlers;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Models.Media;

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
                MediaProfileEndpointHandler.CreateMediaProfileHandler<TmdbMovieDto>(
                    MediaType.Movie,
                    "movies"
                )
            )
            .WithName("GetMovieProfile");

        var movies = app.MapGroup("/movies");

        movies.MapGet(
            "/now_playing",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                MediaType.Movie,
                TmdbMoviesLists.NowPlaying
            )
        );

        movies.MapGet(
            "/popular",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                MediaType.Movie,
                TmdbMoviesLists.Popular
            )
        );
        movies.MapGet(
            "/top_rated",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                MediaType.Movie,
                TmdbMoviesLists.TopRated
            )
        );
        movies.MapGet(
            "/upcoming",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                MediaType.Movie,
                TmdbMoviesLists.Upcoming
            )
        );
    }
}
