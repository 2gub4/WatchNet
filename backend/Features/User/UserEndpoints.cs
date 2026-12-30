using System.Security.Claims;
using WatchNet.Data;
using WatchNet.Data.Queries;
using WatchNet.Shared.Auth;

namespace WatchNet.Features.User;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var users = app.MapGroup("/user").RequireAuthorization();

        users
            .MapGet(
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
            .WithName("GetCurrentUser");

        users
            .MapGet(
                "/{username}/profile",
                async (
                    string username,
                    ClaimsPrincipal claims,
                    HttpContext httpContext,
                    ProfileAccessService accessService,
                    IWatchNetDbContext dbContext,
                    CancellationToken ct
                ) =>
                {
                    var access = await accessService.ResolveAccessAsync(
                        claims,
                        httpContext,
                        username,
                        requirePublicProfile: false,
                        ct: ct
                    );

                    if (access.Status != ProfileAccessStatus.Allowed)
                    {
                        return access.Status switch
                        {
                            ProfileAccessStatus.Unauthorized => Results.Unauthorized(),
                            ProfileAccessStatus.NotFound => Results.NotFound(),
                            ProfileAccessStatus.Forbidden => Results.Forbid(),
                            _ => Results.Forbid(),
                        };
                    }

                    var profile = await dbContext.GetUserProfileAsync(access.Target!, access.IsOwner, ct);
                    return profile is null ? Results.NotFound() : Results.Ok(profile);
                }
            )
            .WithName("GetUserProfile");
    }
}
