using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Data.Queries;
using WatchNet.Shared.Auth;
using WatchNet.Shared.Utilities;
using WatchNet.Shared.Validation;

namespace WatchNet.Features.Auth;

public class LoginUser
{
    public record LoginRequest(
        [Required] [MaxLength(UserConstraints.EmailMaxLength)] string Identifier,
        [Required] [MaxLength(UserConstraints.PasswordMaxLength)] string Password
    );

    public static void MapLoginEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(
            "/auth/login",
            async (
                LoginRequest request,
                SignInManager<WatchNetUser> signInManager,
                UserManager<WatchNetUser> userManager,
                ITokenService tokenService,
                IWatchNetDbContext dbContext,
                CancellationToken ct
            ) =>
            {
                var login = request.Identifier;

                var user = RegexPatterns.Email().IsMatch(login)
                    ? await userManager.FindByEmailAsync(login)
                    : await userManager.FindByNameAsync(login);

                if (user is null)
                    return Results.Unauthorized();

                var signInResult = await signInManager.CheckPasswordSignInAsync(
                    user,
                    request.Password,
                    lockoutOnFailure: true
                );

                if (signInResult.IsLockedOut)
                {
                    return Results.Problem(
                        title: "Account temporarily locked",
                        detail: "Too many failed login attempts. Please try again later.",
                        statusCode: StatusCodes.Status423Locked
                    );
                }

                if (!signInResult.Succeeded)
                    return Results.Unauthorized();

                await dbContext.CreateUserLoginEventAsync(user.Id, Data.Enums.LoginMethod.Credentials, ct);

                var roles = await userManager.GetRolesAsync(user);

                var accessToken = tokenService.GenerateJwtToken(user, roles);

                return Results.Ok(new { accessToken.TokenValue, accessToken.ExpirationTime });
            }
        );
    }
}
