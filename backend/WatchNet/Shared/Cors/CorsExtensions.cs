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
                var allowedOrigins = originsString.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                policy.WithOrigins(allowedOrigins);

                if (builder.Environment.IsDevelopment())
                {
                    policy.AllowAnyHeader()
                        .AllowAnyMethod();
                }
                else
                {
                    policy.WithHeaders(HeaderNames.Authorization, HeaderNames.ContentType);
                }
            });
        });
        return builder;
    }

}
