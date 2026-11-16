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
            .Services.AddHttpClient<IOmdbClient, OmdbClient>(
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

        return builder;
    }
}
