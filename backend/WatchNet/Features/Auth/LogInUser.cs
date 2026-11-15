using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;
using WatchNet.Data.Entities;
using WatchNet.Shared.Auth;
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
            async (LoginRequest request, UserManager<WatchNetUser> userManager, IOptions<JwtOptions> jwtOptions) =>
            {

                var login = request.Identifier;

                var user = RegexConstants.EmailRegex.IsMatch(request.Identifier) ?
                    await userManager.FindByEmailAsync(login) :
                    await userManager.FindByNameAsync(login);

                if (user is null ||
                    !await userManager.CheckPasswordAsync(user, request.Password))
                {
                    return Results.Unauthorized();
                }

                //if (!await userManager.IsEmailConfirmedAsync(user))
                //{
                //    return Results.Problem("E-mail address not confirmed", statusCode: 403);
                //}

                var roles = await userManager.GetRolesAsync(user);

                var signingKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtOptions.Value.SecretKey)
                );

                var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

                List<Claim> claims =
                [
                    new(JwtRegisteredClaimNames.Sub, user.Id),
                    new(JwtRegisteredClaimNames.Email, user.Email!),
                    ..roles.Select(r => new Claim(ClaimTypes.Role, r))
                ];

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(jwtOptions.Value.ExpirationInMinutes),
                    SigningCredentials = credentials,
                    Issuer = jwtOptions.Value.Issuer,
                    Audience = jwtOptions.Value.Audience
                };

                var tokenHandler = new JsonWebTokenHandler();

                string accessToken = tokenHandler.CreateToken(tokenDescriptor);

                return Results.Ok(new { accessToken });
            }
        );
    }
}