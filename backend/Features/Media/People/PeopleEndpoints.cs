using System.Security.Claims;
using WatchNet.Data;
using WatchNet.Data.Enums;
using WatchNet.Data.Queries;
using WatchNet.Features.Media.TmdbHandlers;
using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Models.Media;
using WatchNet.Shared.ApiClients.TmdbApi;
using WatchNet.Shared.Auth;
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
                "/person/{id:int}",
                async (
                    int id,
                    ClaimsPrincipal principal,
                    HttpContext context,
                    ITmdbClient tmdbClient,
                    IWatchNetDbContext dbContext,
                    CancellationToken ct
                ) =>
                {
                    var person = await tmdbClient.GetMediaDetailsAsync<TmdbPersonDto>(
                        id,
                        context.Request.GetLanguageFromRequest(),
                        ct
                    );

                    if (person is null)
                        return Results.NotFound();

                    //opracować wynik przynależności do tabeli ulubionych twórców/aktorów, które będą implementowane wiele później (jeśli w ogóle)
                    var containingLists = await dbContext.GetContainingListsAsync(
                        principal.GetUserId(),
                        person.TmdbId,
                        MediaType.Person,
                        ct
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
