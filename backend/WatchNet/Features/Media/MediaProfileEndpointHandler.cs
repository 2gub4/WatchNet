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
            cancellationToken
        ) =>
        {
            var media = await tmdbClient.GetMediaDetailsAsync<TDto>(
                id,
                context.Request.GetLanguageFromRequest()
            );

            if (media is null)
                return Results.NotFound();

            var externalRatings = !string.IsNullOrWhiteSpace(media.ImdbId)
                ? await omdbClient.GetRatingsAsync(media.ImdbId)
                : null;

            await dbContext.EnsureMediaItemExistsAsync(
                MediaItemDto.FromTmdb(media, mediaType),
                cancellationToken
            );

            var streamingUrl = parser.ParseStreamingUrl(
                streamingMediaType,
                media.Title ?? string.Empty,
                media.TmdbId
            );


            var userId = principal.GetUserId();

            var userRating = await dbContext.GetUserRatingAsync(
                userId,
                media.TmdbId,
                mediaType,
                cancellationToken
            );

            var containingLists = await dbContext.GetContainingListsAsync(
                userId,
                media.TmdbId,
                mediaType,
                cancellationToken
            );

            var usersRatings = await dbContext.GetMediaRatingsAsync(
                media.TmdbId,
                mediaType,
                excludeUserId: userId,
                cancellationToken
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
