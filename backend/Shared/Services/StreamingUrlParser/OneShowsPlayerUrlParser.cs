using Microsoft.Extensions.Options;
using WatchNet.Shared.Utilities;

namespace WatchNet.Shared.Services.StreamingUrlParser;

public sealed class OneShowsPlayerUrlParser(IOptions<StreamingUrlParserOptions> options)
    : IStreamingUrlParser
{
    private readonly string _baseUrl = options.Value.StreamingPlatform.TrimEnd('/');

    public string ParseStreamingUrl(string mediaType, string title, int tmdbId)
    {
        return $"{_baseUrl}/{mediaType.ToLowerInvariant()}/{tmdbId}-{title.ToKebabCase()}?streaming=true";
    }
}
