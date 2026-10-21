using Microsoft.Extensions.Options;

namespace WatchNet.Shared.TmdbApi
{
    public static class TmdbClientExtensions
    {
        public static IHostApplicationBuilder RegisterTmdbApiHttpClient(this IHostApplicationBuilder builder)
        {
            builder.Services.AddOptions<TmdbClientOptions>()
            .Bind(builder.Configuration.GetSection(TmdbClientOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

            builder.Services.AddHttpClient<TmdbApiClient>((serviceProvider, client) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<TmdbClientOptions>>().Value;

                client.BaseAddress = new Uri(options.BaseUrl);
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {options.AccessTokenKey}");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

            return builder;
        }

    }
}
