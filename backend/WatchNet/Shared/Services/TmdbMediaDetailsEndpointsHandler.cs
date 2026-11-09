using WatchNet.Models.Dtos;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Shared.ApiClients;
using WatchNet.Shared.ApiClients.OmdbApi;
using WatchNet.Shared.ApiClients.TmdbApi;

namespace WatchNet.Shared.Services;

public static class TmdbMediaDetailsEndpointsHandler
{
    public static Func<int, HttpContext, ITmdbClient, IOmdbClient, Task<IResult>> CreateMediaDetailsHandler<TDto>()
        where TDto : class, ITmdbMediaDto
    {
        return async (id, context, tmdbClient, omdbClient) =>
        {
            var media = await tmdbClient.GetMediaDetailsAsync<TDto>(id, context.Request.GetLanguageFromRequest());

            if (media is null) return Results.NotFound();

            if (media is TmdbMovieDto movie)
            {
                var ratings = await omdbClient.GetRatingsAsync(movie.ImdbId);
                return Results.Ok(new
                {
                    Movie = movie,
                    Ratings = ratings,
                    CustomFields = new
                    {
                        movie.PolishReleaseDate,
                        movie.ProductionCompany,
                        movie.WatchProviders
                        //needs filling with parameters that have [JsonIgnore] attribute inside this DTO
                    }
                });
            }

            if (media is TmdbTvSeriesDto tvShow)
            {
                var ratings = await omdbClient.GetRatingsAsync(tvShow.ImdbId);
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
                        //needs filling with parameters that have [JsonIgnore] attribute inside this DTO
                    }
                });
            }

            return Results.Ok(media);
        };
    }
}