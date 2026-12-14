using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;

namespace WatchNet.Shared.Auth;

public sealed class TokenService : ITokenService
{
    private readonly JwtOptions _options;
    private readonly SigningCredentials _credentials;
    private readonly JsonWebTokenHandler _handler = new();

    public TokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
        _credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey)),
            SecurityAlgorithms.HmacSha256
        );
    }

    public JwtToken GenerateJwtToken(WatchNetUser user, IEnumerable<string> roles)
    {
        List<Claim> claims =
        [
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Nickname, user.UserName!),
            .. roles.Select(r => new Claim(ClaimTypes.Role, r)),
        ];

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_options.ExpirationInMinutes),
            SigningCredentials = _credentials,
            Issuer = _options.Issuer,
            Audience = _options.Audience,
        };

        return new JwtToken(_handler.CreateToken(descriptor), descriptor.Expires);
    }

    // TODO: implement public RefreshToken GenerateRefreshToken(WatchNetUser user, IEnumerable<string> roles);
}
