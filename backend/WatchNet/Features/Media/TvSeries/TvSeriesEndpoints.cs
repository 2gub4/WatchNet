using WatchNet.Data.Enums;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Models.Media;
using WatchNet.Shared.Services.TmdbHandlers;

namespace WatchNet.Features.Media.TvSeries;

public static class TvSeriesEndpoints
{
    public static void MapTvSeriesEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
            "/tv-series/details/{id:int}",
            TmdbMediaEndpointsHandler.CreateMediaDetailsHandler<TmdbTvSeriesDto>()
        );

        app.MapGet(
                "tv-series/{id:int}",
                MediaProfileEndpointHandler.CreateMediaProfileHandler<TmdbTvSeriesDto>(
                    MediaType.TvSeries,
                    "tv"
                )
            )
            .WithName("GetTvSeriesProfile");

        var movies = app.MapGroup("/tv-series");

        movies.MapGet(
            "/airing_today",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                "tv",
                TmdbTvSeriesLists.AiringToday
            )
        );

        movies.MapGet(
            "/popular",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                "tv",
                TmdbTvSeriesLists.Popular
            )
        );
        movies.MapGet(
            "/top_rated",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                "tv",
                TmdbTvSeriesLists.TopRated
            )
        );
        movies.MapGet(
            "/on_the_air",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                "tv",
                TmdbTvSeriesLists.OnTheAir
            )
        );
    }
}
