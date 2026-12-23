using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using WatchNet.Shared.Auth.AuthorizationHandlers;

namespace WatchNet.Shared.Auth;

public static class AuthExtensions
{
    private const string oAuth2Section = "Secrets:OAuth2:";
    public const string EmailVerifiedClaimType = "email_verified";

    public static void AddAuth(this IServiceCollection services, IConfiguration config)
    {
        services
            .AddOptions<JwtOptions>()
            .Bind(config.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<ClientsOptions>()
            .Bind(config.GetSection(ClientsOptions.SectionName))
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
            .AddCookie(IdentityConstants.ExternalScheme, options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.ExpireTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddGoogle(options =>
            {
                options.SignInScheme = IdentityConstants.ExternalScheme;
                options.ClientId = config[$"{oAuth2Section}Google:ClientId"]!;
                options.ClientSecret = config[$"{oAuth2Section}Google:ClientSecret"]!;

                options.ClaimActions.MapJsonKey(EmailVerifiedClaimType, "email_verified");
                options.ClaimActions.MapJsonKey(EmailVerifiedClaimType, "verified_email");
            })
            .AddFacebook(options =>
            {
                options.SignInScheme = IdentityConstants.ExternalScheme;
                options.AppId = config[$"{oAuth2Section}Facebook:AppId"]!;
                options.AppSecret = config[$"{oAuth2Section}Facebook:AppSecret"]!;
            });

        services.AddScoped<IAuthorizationHandler, ConfirmedEmailAuthHandler>();

        services.AddScoped<IAuthService, AuthService>();

        services
            .AddAuthorizationBuilder()
            .AddPolicy(AuthPolicies.ConfirmedEmail, policy =>
                policy.RequireAuthenticatedUser().AddRequirements(new ConfirmedEmailRequirement())
            );
    }
}
