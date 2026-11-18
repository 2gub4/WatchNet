using WatchNet.Models.Dtos.Tmdb;
using WatchNet.Shared.Services;

namespace WatchNet.Features.Media.People;

public static class PeopleEndpoints
{
    public static void MapPeopleEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
            "person/details/{id:int}",
            TmdbMediaEndpointsHandler.CreateMediaDetailsHandler<TmdbPersonDto>()
        );
    }
}
