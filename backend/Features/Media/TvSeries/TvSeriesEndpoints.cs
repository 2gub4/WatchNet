using WatchNet.Data.Enums;
using WatchNet.Features.Media.TmdbHandlers;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Models.Media;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Services.StreamingUrlParser;
using WatchNet.Shared.Utilities;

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

        tvSeries
            .MapGet(
                "/{id:int}/seasons/{seasonNumber:int}",
                async (
                    int id,
                    int seasonNumber,
                    HttpContext context,
                    ITmdbClient tmdbClient,
                    IStreamingUrlParser parser,
                    CancellationToken ct
                ) =>
                {
                    if (id <= 0)
                        return Results.BadRequest("Series ID must be greater than zero.");

                    if (seasonNumber < 0)
                        return Results.BadRequest("Season number cannot be negative.");

                    var lang = context.Request.GetLanguageFromRequest();
                    var seasonTask = tmdbClient.GetTvSeasonDetailsAsync(id, seasonNumber, lang, ct);
                    var seriesTask = tmdbClient.GetMediaDetailsAsync<TmdbTvSeriesDto>(id, lang, ct);

                    await Task.WhenAll(seasonTask, seriesTask);

                    var season = seasonTask.Result;
                    if (season is null)
                        return Results.NotFound();

                    var series = seriesTask.Result;
                    var streamingUrl = series is not null
                        ? parser.ParseStreamingUrl("tv", series.Title, series.TmdbId)
                        : null;

                    return Results.Ok(
                        new MediaProfile<TmdbTvSeasonDto>(season)
                        {
                            StreamingLink = streamingUrl,
                        }
                    );
                }
            )
            .WithName("GetTvSeasonDetails");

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
