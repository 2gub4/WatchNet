using System.Security.Claims;

namespace WatchNet.Features.User;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/me", async (ClaimsPrincipal claimsPrincipal) =>
            {
                // stowrzyć queries do pobierania statystyk i informacji o profilu
                return Results.Ok(claimsPrincipal.Claims.ToDictionary(c => c.Type, c => c.Value));
            })
            .RequireAuthorization();
    }
}
