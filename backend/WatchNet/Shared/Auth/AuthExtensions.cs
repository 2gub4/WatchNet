using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using WatchNet.Shared.Auth.AuthorizationHandlers;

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

        services.AddScoped<IAuthorizationHandler, ConfirmedEmailAuthHandler>();
        services
            .AddAuthorizationBuilder()
            .AddPolicy(
                AuthPolicies.ConfirmedEmail,
                policy =>
                    policy
                        .RequireAuthenticatedUser()
                        .AddRequirements(new ConfirmedEmailRequirement())
            );
    }
}
