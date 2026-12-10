using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace WatchNet.Shared.Auth;

public class JwtBearerOptionsSetup(IOptions<JwtOptions> jwtOptions)
    : IConfigureNamedOptions<JwtBearerOptions>
{
    public void Configure(string? name, JwtBearerOptions bearerOptions)
    {
        if (name == JwtBearerDefaults.AuthenticationScheme)
        {
            Configure(bearerOptions);
        }
    }

    public void Configure(JwtBearerOptions bearerOptions)
    {
        var options = jwtOptions.Value;

        bearerOptions.TokenValidationParameters.ValidIssuer = options.Issuer;
        bearerOptions.TokenValidationParameters.ValidAudience = options.Audience;
        bearerOptions.TokenValidationParameters.ValidateIssuerSigningKey = true;
        bearerOptions.TokenValidationParameters.IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(options.SecretKey)
        );
    }
}
