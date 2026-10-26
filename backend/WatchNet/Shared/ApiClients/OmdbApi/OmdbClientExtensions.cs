using Microsoft.Extensions.Options;
using WatchNet.Shared.ApiClients.TmdbApi;

namespace WatchNet.Shared.ApiClients.OmdbApi;

public static class OmdbClientExtensions
{
    public static IHostApplicationBuilder AddOmdbApiHttpClient(this IHostApplicationBuilder builder)
    {
        builder.Services.AddOptions<OmdbClientOptions>()
        .Bind(builder.Configuration.GetSection(OmdbClientOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();

        builder.Services.AddHttpClient<OmdbApiClient>("OmdbClient", (serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<OmdbClientOptions>>().Value;

            client.BaseAddress = new Uri(options.OmdbApiBaseUrl);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        })
        .AddStandardResilienceHandler();

        return builder;
    }
}
