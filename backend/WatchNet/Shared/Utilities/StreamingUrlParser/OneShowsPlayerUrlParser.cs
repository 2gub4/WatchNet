using Microsoft.Extensions.Options;

namespace WatchNet.Shared.Utilities.StreamingUrlParser;

public class OneShowsPlayerUrlParser(IOptions<StreamingUrlParserOptions> options)
    : IStreamingUrlParser
{
    public string ParseStreamingUrl(string mediaType, string title, string tmdbId)
    {
        return $"{options.Value.StreamingPlatform}{mediaType.ToLower()}/{tmdbId}-{title.ToKebabCase()}?streaming=true";
    }
}
