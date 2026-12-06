using System.Security.Claims;
using WatchNet.Data;
using WatchNet.Data.Enums;
using WatchNet.Data.Queries;
using WatchNet.Models.Dtos;
using WatchNet.Models.Media;
using WatchNet.Shared.ApiClients.OmdbApi;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Auth;
using WatchNet.Shared.Services.StreamingUrlParser;
using WatchNet.Shared.Utilities;

namespace WatchNet.Features.Media;

public static class MediaProfileEndpointHandler
{
    public static Func<
        int,
        ClaimsPrincipal,
        HttpContext,
        ITmdbClient,
        IOmdbClient,
        IWatchNetDbContext,
        IStreamingUrlParser,
        CancellationToken,
        Task<IResult>
    > CreateMediaProfileHandler<TDto>(MediaType mediaType, string streamingMediaType)
        where TDto : class, ITmdbWatchableDto
    {
        return async (
            id,
            principal,
            context,
            tmdbClient,
            omdbClient,
            dbContext,
            parser,
            ct
        ) =>
        {
            var media = await tmdbClient.GetMediaDetailsAsync<TDto>(
                id,
                context.Request.GetLanguageFromRequest(),
                ct
            );

            if (media is null)
                return Results.NotFound();

            await dbContext.EnsureMediaItemExistsAsync(
                MediaItemDto.FromTmdb(media, mediaType),
                ct
            );

            var streamingUrl = parser.ParseStreamingUrl(
                streamingMediaType,
                media.Title ?? string.Empty,
                media.TmdbId
            );

            var externalRatings = !string.IsNullOrWhiteSpace(media.ImdbId)
                ? await omdbClient.GetRatingsAsync(media.ImdbId, ct)
                : null;

            var userId = principal.GetUserId();

            var userRating = await dbContext.GetUserRatingAsync(
                userId,
                media.TmdbId,
                mediaType,
                ct
            );

            var containingLists = await dbContext.GetContainingListsAsync(
                userId,
                media.TmdbId,
                mediaType,
                ct
            );

            var usersRatings = await dbContext.GetMediaRatingsAsync(
                media.TmdbId,
                mediaType,
                excludeUserId: userId,
                ct
            );

            return Results.Ok(
                new MediaProfile<TDto>(media)
                {
                    OmdbRatings = externalRatings,
                    WatchNetRatings = usersRatings,
                    UserRating = userRating,
                    ContainingLists = containingLists,
                    StreamingLink = streamingUrl,
                }
            );
        };
    }
}
