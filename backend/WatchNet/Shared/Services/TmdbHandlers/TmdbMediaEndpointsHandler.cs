using WatchNet.Data;
using WatchNet.Models.Dtos;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Shared.ApiClients.OmdbApi;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Utilities;

namespace WatchNet.Shared.Services.TmdbHandlers;

public static class TmdbMediaEndpointsHandler
{
    public static Func<
        int,
        HttpContext,
        ITmdbClient,
        IOmdbClient,
        Task<IResult>
    > CreateMediaDetailsHandler<TDto>()
        where TDto : class, ITmdbMediaDto
    {
        return async (id, context, tmdbClient, omdbClient) =>
        {
            var media = await tmdbClient.GetMediaDetailsAsync<TDto>(
                id,
                context.Request.GetLanguageFromRequest()
            );

            if (media is null)
                return Results.NotFound();

            if (media is TmdbMovieDto movie)
            {
                var ratings = await omdbClient.GetRatingsAsync(movie.ImdbId);
                return Results.Ok(new { Movie = movie, Ratings = ratings });
            }

            if (media is TmdbTvSeriesDto tvShow)
            {
                var ratings = await omdbClient.GetRatingsAsync(tvShow.ImdbId);
                return Results.Ok(new { TvShow = tvShow, Ratings = ratings });
            }

            return Results.Ok(media);
        };
    }
}
