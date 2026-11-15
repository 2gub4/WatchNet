using System.Security.Claims;

namespace WatchNet.Features.User;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
            //this endpoint will return data and user stats that will be displayed in user profile -> needs proper implementation
            // for now it returns dictionary of claims exposing jwt structure
            app.MapGet("/me",
                async(ClaimsPrincipal claimsPrincipal) =>
                {
                    return Results.Ok(claimsPrincipal.Claims.ToDictionary(c => c.Type, c => c.Value));
                }
            ).RequireAuthorization();

    }
}
