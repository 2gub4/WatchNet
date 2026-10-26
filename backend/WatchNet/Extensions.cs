using WatchNet.Utilities.StreamingUrlParser;

namespace WatchNet
{
    public static class Extensions
    {
        public static IHostApplicationBuilder AddStreamingUrlParser(this IHostApplicationBuilder builder)
        {
            builder.Services.Configure<StreamingUrlParserOptions>(builder.Configuration.GetSection("Secrets"));
            builder.Services.AddSingleton<IStreamingUrlParser, OneShowsPlayerUrlParser>();
            return builder;
        }
    }
}
