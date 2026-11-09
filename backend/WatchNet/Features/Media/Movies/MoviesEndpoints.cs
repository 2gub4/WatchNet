using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Models.Media;
using WatchNet.Shared.Services;

namespace WatchNet.Features.Media.Movies;

public static class MoviesEndpoints
{
    public static void MapMoviesEndpoints(this IEndpointRouteBuilder app)
    {

        app.MapGet("/movie/details/{id:int}", TmdbMediaDetailsEndpointsHandler.CreateMediaDetailsHandler<TmdbMovieDto>());

        var movies = app.MapGroup("/movies");

        movies.MapGet("/now_playing", 
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler("movie", 
                TmdbMoviesLists.NowPlaying
            )
        );

        movies.MapGet("/popular", 
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler("movie", 
                TmdbMoviesLists.Popular
            )
        );
        movies.MapGet("/top_rated", 
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler("movie", 
                TmdbMoviesLists.TopRated
            )
        );
        movies.MapGet("/upcoming", 
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler("movie", 
                TmdbMoviesLists.Upcoming
            )
        );
    }
}
