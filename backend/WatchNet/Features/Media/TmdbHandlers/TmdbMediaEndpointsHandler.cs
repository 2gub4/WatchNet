using WatchNet.Models.Dtos;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Shared.ApiClients.OmdbApi;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Utilities;

namespace WatchNet.Features.Media.TmdbHandlers;

public static class TmdbMediaEndpointsHandler
{
    public static Func<
        int,
        HttpContext,
        ITmdbClient,
        IOmdbClient,
        CancellationToken,
        Task<IResult>
    > CreateMediaDetailsHandler<TDto>()
        where TDto : class, ITmdbMediaDto
    {
        return async (id, context, tmdbClient, omdbClient, ct) =>
        {
            var media = await tmdbClient.GetMediaDetailsAsync<TDto>(
                id,
                context.Request.GetLanguageFromRequest(),
                ct
            );

            if (media is null)
                return Results.NotFound();

            if (media is TmdbMovieDto movie)
            {
                var ratings = await omdbClient.GetRatingsAsync(movie.ImdbId, ct);
                return Results.Ok(new { Movie = movie, Ratings = ratings });
            }

            if (media is TmdbTvSeriesDto tvShow)
            {
                var ratings = await omdbClient.GetRatingsAsync(tvShow.ImdbId, ct);
                return Results.Ok(new { TvShow = tvShow, Ratings = ratings });
            }

            return Results.Ok(media);
        };
    }
}
