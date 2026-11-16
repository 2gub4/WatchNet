using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using WatchNet.Shared.Services;

namespace WatchNet.Shared.Auth;

public static class AuthExtensions
{
    private const string oAuth2Section = "Secrets:OAuth2:";

    public static void AddAuth(this IServiceCollection services, IConfiguration config)
    {
        services
            .AddOptions<JwtOptions>()
            .Bind(config.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.ConfigureOptions<JwtBearerOptionsSetup>();

        services.AddScoped<ITokenService, TokenService>();

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer()
            .AddGoogle(options =>
            {
                options.ClientId = config[$"{oAuth2Section}Google:ClientId"]!;
                options.ClientSecret = config[$"{oAuth2Section}Google:ClientSecret"]!;
            })
            .AddFacebook(options =>
            {
                options.AppId = config[$"{oAuth2Section}Facebook:AppId"]!;
                options.AppSecret = config[$"{oAuth2Section}Facebook:AppSecret"]!;
            });

        services.AddAuthorization();
    }
}
