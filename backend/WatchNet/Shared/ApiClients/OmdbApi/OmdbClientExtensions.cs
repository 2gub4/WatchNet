using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Options;

namespace WatchNet.Shared.ApiClients.OmdbApi;

public static class OmdbClientExtensions
{
    public static IHostApplicationBuilder AddOmdbClient(this IHostApplicationBuilder builder)
    {
        builder
            .Services.AddOptions<OmdbClientOptions>()
            .Bind(builder.Configuration.GetSection(OmdbClientOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        builder
            .Services.AddHttpClient<OmdbClient>(
                (serviceProvider, client) =>
                {
                    var options = serviceProvider
                        .GetRequiredService<IOptions<OmdbClientOptions>>()
                        .Value;
                    client.BaseAddress = new Uri(options.BaseUrl);
                    client.DefaultRequestHeaders.Add("Accept", "application/json");
                }
            )
            .AddStandardResilienceHandler();

        builder.Services.AddTransient<IOmdbClient>(serviceProvider => new OmdbCacher(
            serviceProvider.GetRequiredService<OmdbClient>(),
            serviceProvider.GetRequiredService<HybridCache>()
        ));

        return builder;
    }
}
