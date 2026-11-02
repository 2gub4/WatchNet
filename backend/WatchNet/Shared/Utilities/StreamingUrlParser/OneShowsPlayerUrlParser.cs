using Microsoft.Extensions.Options;

namespace WatchNet.Shared.Utilities.StreamingUrlParser;

public class OneShowsPlayerUrlParser(IOptions<StreamingUrlParserOptions> options) : IStreamingUrlParser
{

    public string ParseStreamingUrl(string mediaType, string title, string tmdbId)
    {
        var kebabbedTitle = title.ToLower().Replace(' ', '-');
        return $"{options.Value.StreamingPlatform}{mediaType.ToLower()}/{tmdbId}-{kebabbedTitle}?streaming=true";
    }
}
