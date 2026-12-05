using Microsoft.Extensions.Caching.Hybrid;

namespace WatchNet.Shared.Services;

public static class CachingExtensions
{
    public static void AddHybridCaching(this IServiceCollection services)
    {
        services.AddHybridCache(options =>
            {
                options.DefaultEntryOptions = new HybridCacheEntryOptions
                {
                    Expiration = TimeSpan.FromMinutes(5),
                    LocalCacheExpiration = TimeSpan.FromMinutes(5)
                };

                //dodać serializację jak zrozumiem do czego służy i rozważę czy potrzebna
            }
        );
    }
}
