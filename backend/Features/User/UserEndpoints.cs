using System.Security.Claims;
using WatchNet.Data;
using WatchNet.Data.Queries;
using WatchNet.Shared.Auth;

namespace WatchNet.Features.User;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
                "/me",
                async (
                    ClaimsPrincipal principal,
                    IWatchNetDbContext dbContext,
                    CancellationToken ct
                ) =>
                {
                    var userId = principal.GetUserId();
                    if (userId is null)
                        return Results.Unauthorized();

                    var currentUser = await dbContext.GetCurrentUserAsync(userId, ct);

                    return currentUser is null
                        ? Results.Unauthorized()
                        : Results.Ok(currentUser);
                }
            )
            .RequireAuthorization()
            .WithName("GetCurrentUser");
    }
}
