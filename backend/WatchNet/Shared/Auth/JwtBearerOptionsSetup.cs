using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;

namespace WatchNet.Shared.Authentication;

public class JwtBearerOptionsSetup(IOptions<AuthOptions> authOptions) : IConfigureNamedOptions<JwtBearerOptions>
{
    public void Configure(string? name, JwtBearerOptions options)
    {
        // Configure for the default JWT Bearer scheme or any named scheme
        if (name == JwtBearerDefaults.AuthenticationScheme || string.IsNullOrEmpty(name))
        {
            Configure(options);
        }
    }

    public void Configure(JwtBearerOptions options)
    {
        options.Authority = authOptions.Value.Authority;
        options.Audience = authOptions.Value.Audience;
        options.MapInboundClaims = false;
        options.RequireHttpsMetadata = false;
    }
}
