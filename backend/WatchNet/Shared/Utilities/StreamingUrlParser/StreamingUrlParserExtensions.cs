namespace WatchNet.Shared.Utilities.StreamingUrlParser;

public static class StreamingUrlParserExtensions
{
    public static IHostApplicationBuilder AddStreamingUrlParser(
        this IHostApplicationBuilder builder
    )
    {
        builder
            .Services.AddOptions<StreamingUrlParserOptions>()
            .Bind(builder.Configuration.GetSection(StreamingUrlParserOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        builder.Services.AddSingleton<IStreamingUrlParser, OneShowsPlayerUrlParser>();

        return builder;
    }
}
