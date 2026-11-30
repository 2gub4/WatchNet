using WatchNet.Data.Enums;
using WatchNet.Features.Media.TmdbHandlers;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Models.Media;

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

        var tvSeries = app.MapGroup("/tv-series");

        tvSeries.MapGet(
            "/airing_today",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                MediaType.TvSeries,
                TmdbTvSeriesLists.AiringToday
            )
        );

        tvSeries.MapGet(
            "/popular",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                MediaType.TvSeries,
                TmdbTvSeriesLists.Popular
            )
        );
        tvSeries.MapGet(
            "/top_rated",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                MediaType.TvSeries,
                TmdbTvSeriesLists.TopRated
            )
        );
        tvSeries.MapGet(
            "/on_the_air",
            TmdbListsEndpointsHandler.CreateTmdbListsEndpointsHandler(
                MediaType.TvSeries,
                TmdbTvSeriesLists.OnTheAir
            )
        );
    }
}
