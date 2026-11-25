using System.Security.Claims;
using WatchNet.Data;
using WatchNet.Data.Enums;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Models.Media;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Helpers;
using WatchNet.Shared.Services.Queries;
using WatchNet.Shared.Services.TmdbHandlers;
using WatchNet.Shared.Utilities;

namespace WatchNet.Features.Media.People;

public static class PeopleEndpoints
{
    public static void MapPeopleEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
            "person/details/{id:int}",
            TmdbMediaEndpointsHandler.CreateMediaDetailsHandler<TmdbPersonDto>()
        );

        app.MapGet(
                "/person/{id}",
                async (
                    int id,
                    ClaimsPrincipal principal,
                    HttpContext context,
                    ITmdbClient tmdbClient,
                    IWatchNetDbContext dbContext,
                    CancellationToken cancellationToken
                ) =>
                {
                    var person = await tmdbClient.GetMediaDetailsAsync<TmdbPersonDto>(
                        id,
                        context.Request.GetLanguageFromRequest()
                    );

                    if (person is null)
                        return Results.NotFound();

                    //opracować wynik przynależności do tabeli ulubionych twórców/aktorów, które będą implementowane wiele później (jeśli w ogóle)
                    var containingLists = await dbContext.GetContainingListsAsync(
                        UidExtractor.GetUserId(principal),
                        person.TmdbId,
                        MediaType.Person,
                        cancellationToken
                    );

                    return Results.Ok(
                        new MediaProfile<TmdbPersonDto>(person)
                        {
                            ContainingLists = containingLists,
                        }
                    );
                }
            )
            .WithName("GetPersonProfile");
    }
}
