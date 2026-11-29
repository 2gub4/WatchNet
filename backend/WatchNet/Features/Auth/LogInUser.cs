using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Data.Queries;
using WatchNet.Shared.Auth;
using WatchNet.Shared.Utilities;

namespace WatchNet.Features.Auth;

public class LoginUser
{
    public record LoginRequest(
        [Required] [MaxLength(256)] string Identifier,
        [Required] string Password
    );

    public static void MapLoginEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(
            "/auth/login",
            async (
                LoginRequest request,
                UserManager<WatchNetUser> userManager,
                IOptions<JwtOptions> jwtOptions,
                ITokenService tokenService,
                IWatchNetDbContext dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                var login = request.Identifier;

                var user = RegexPatterns.Email().IsMatch(request.Identifier)
                    ? await userManager.FindByEmailAsync(login)
                    : await userManager.FindByNameAsync(login);

                if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
                {
                    return Results.Unauthorized();
                }

                await dbContext.CreateUserLoginEventAsync(user.Id, cancellationToken);

                var roles = await userManager.GetRolesAsync(user);

                var accessToken = tokenService.GenerateJwtToken(user, roles);

                return Results.Ok(new { accessToken.TokenValue, accessToken.ExpirationTime });
            }
        );
    }
}
