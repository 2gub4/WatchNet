using Microsoft.Extensions.Options;

namespace WatchNet.Shared.Utilities.StreamingUrlParser;

public sealed class OneShowsPlayerUrlParser(IOptions<StreamingUrlParserOptions> options)
    : IStreamingUrlParser
{
    private readonly string _baseUrl = options.Value.StreamingPlatform.TrimEnd('/');

    public string ParseStreamingUrl(string mediaType, string title, int tmdbId)
    {
        return $"{_baseUrl}/{mediaType.ToLowerInvariant()}/{tmdbId}-{title.ToKebabCase()}?streaming=true";
    }
}
