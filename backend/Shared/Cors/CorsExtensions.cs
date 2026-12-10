using Microsoft.Net.Http.Headers;

namespace WatchNet.Shared.Cors;

public static class CorsExtensions
{
    public static IHostApplicationBuilder SetupCors(this IHostApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                var originsString = builder.Configuration["Cors:AllowedOrigins"] ?? string.Empty;
                var allowedOrigins = originsString.Split(
                    ';',
                    StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
                );
                policy
                    .WithOrigins(allowedOrigins)
                    .AllowCredentials()
                    .WithHeaders(
                        HeaderNames.ContentType,
                        HeaderNames.Authorization,
                        HeaderNames.AcceptLanguage,
                        HeaderNames.XRequestedWith
                    )
                    .WithMethods("GET", "POST", "PUT", "DELETE", "PATCH")
                    .SetPreflightMaxAge(TimeSpan.FromHours(1));
                ;
            });
        });
        return builder;
    }
}
