using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using WatchNet.Data.Entities;
using WatchNet.Shared.Auth;
using WatchNet.Shared.Services;
using WatchNet.Shared.Utilities;

namespace WatchNet.Features.Auth;

public class LoginUser
{
    public record LoginRequest(

        [Required]
        [MaxLength(256)]
        string Identifier,

        [Required]
        string Password
    );

    public static void MapLoginEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/login",
            async (LoginRequest request, 
                UserManager<WatchNetUser> userManager, 
                IOptions<JwtOptions> jwtOptions,
                ITokenService tokenService
            ) =>
            {
                var login = request.Identifier;

                var user = RegexConstants.EmailRegex.IsMatch(request.Identifier) ?
                    await userManager.FindByEmailAsync(login) :
                    await userManager.FindByNameAsync(login);

                if (user is null ||
                    !await userManager.CheckPasswordAsync(user, request.Password)
                )
                {
                    return Results.Unauthorized();
                }

                var roles = await userManager.GetRolesAsync(user);

                var accessToken = tokenService.GenerateJwtToken(user, roles);

                return Results.Ok(
                    new { accessToken.TokenValue,
                        accessToken.ExpirationTime                    
                    }
                );
            }
        );
    }
}